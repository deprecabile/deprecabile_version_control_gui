namespace Deprecabile.GitGui.GitTests;

/// <summary>Prove di check_checkout.ps1, che chiude ogni tappa della roadmap e ogni esecuzione della CI.</summary>
[TestClass]
public sealed class CheckoutScriptTests(TestContext context) : IDisposable
{
    private static readonly string PowerShell = GitSandbox.FindInPath("pwsh.exe");
    private static readonly string Script = FindScript();
    private readonly GitSandbox sandbox = new(context.CancellationToken);

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task Check_CleanCheckoutWithSavedStash_IsAccepted(bool linkedWorktree)
    {
        var checkout = await CreateCheckoutAsync(linkedWorktree);
        await WriteAsync(checkout, "file.txt", "local\n");
        await sandbox.GitAsync(checkout, "stash", "push", "--quiet");

        await AssertAcceptedAsync(checkout);
    }

    [TestMethod]
    [DataRow("file.txt", false, DisplayName = "Modified file")]
    [DataRow("file.txt", true, DisplayName = "Staged file")]
    [DataRow("new.txt", false, DisplayName = "Untracked file")]
    public async Task Check_LocalChange_IsRejected(string file, bool staged)
    {
        var checkout = await CreateCheckoutAsync(linkedWorktree: false);
        await WriteAsync(checkout, file, "local\n");
        if (staged) await sandbox.GitAsync(checkout, "add", "--", file);

        await AssertRejectedAsync(checkout, file);
    }

    [TestMethod]
    public async Task Check_FolderOutsideARepository_IsRejected() =>
        Assert.AreNotEqual(0, (await CheckAsync(sandbox.Root)).ExitCode);

    [TestMethod]
    [DataRow("MERGE_HEAD", false)]
    [DataRow("MERGE_HEAD", true)]
    [DataRow("CHERRY_PICK_HEAD", false)]
    [DataRow("CHERRY_PICK_HEAD", true)]
    [DataRow("REVERT_HEAD", false)]
    [DataRow("REVERT_HEAD", true)]
    [DataRow("sequencer", false)]
    [DataRow("sequencer", true)]
    [DataRow("rebase-merge", false)]
    [DataRow("rebase-merge", true)]
    [DataRow("rebase-apply", false)]
    [DataRow("rebase-apply", true)]
    [DataRow("BISECT_START", false)]
    [DataRow("BISECT_START", true)]
    public async Task Check_PendingOperationWithCleanFiles_IsRejectedUntilItEnds(string marker, bool linkedWorktree)
    {
        var checkout = await CreateCheckoutAsync(linkedWorktree);
        var abort = await SuspendAsync(checkout, marker);
        Assert.AreEqual("", await sandbox.GitAsync(checkout, "status", "--porcelain"), "The files must be clean");

        await AssertRejectedAsync(checkout, marker);

        await sandbox.GitAsync(checkout, abort);
        await AssertAcceptedAsync(checkout);
    }

    [TestMethod]
    public async Task Check_CompletedRebase_IsAccepted()
    {
        var checkout = await CreateCheckoutAsync(linkedWorktree: false);
        await SuspendAsync(checkout, "rebase-merge");
        await sandbox.GitAsync(checkout, "rebase", "--continue");

        await AssertAcceptedAsync(checkout);
    }

    public void Dispose() => sandbox.Dispose();

    /// <summary>Checkout sul branch "current", in conflitto con i due commit del branch "other".</summary>
    private async Task<string> CreateCheckoutAsync(bool linkedWorktree)
    {
        var repository = Directory.CreateDirectory(Path.Combine(sandbox.Root, "repository")).FullName;
        await sandbox.GitAsync(repository, "init", "--quiet");
        await CommitAsync(repository, "base");
        await sandbox.GitAsync(repository, "switch", "--quiet", "-c", "other");
        await CommitAsync(repository, "other 1");
        await CommitAsync(repository, "other 2");
        await sandbox.GitAsync(repository, "switch", "--quiet", "main");

        var checkout = repository;
        if (linkedWorktree)
        {
            checkout = Path.Combine(sandbox.Root, "linked");
            await sandbox.GitAsync(repository, "worktree", "add", "--quiet", "-b", "current", checkout);
        }
        else
        {
            await sandbox.GitAsync(repository, "switch", "--quiet", "-c", "current");
        }

        await CommitAsync(checkout, "current 1");
        await CommitAsync(checkout, "current 2");
        return checkout;
    }

    /// <summary>Lascia in sospeso l'operazione che produce il marcatore e restituisce il comando che la annulla.</summary>
    private async Task<string[]> SuspendAsync(string checkout, string marker)
    {
        switch (marker)
        {
            case "MERGE_HEAD":
                await sandbox.GitAsync(checkout, "merge", "--no-commit", "--no-ff", "--strategy=ours", "other");
                return ["merge", "--abort"];
            case "CHERRY_PICK_HEAD":
                await StopOnConflictAsync(checkout, "cherry-pick", "other");
                return ["cherry-pick", "--abort"];
            case "REVERT_HEAD":
                await StopOnConflictAsync(checkout, "revert", "--no-edit", "HEAD~1");
                return ["revert", "--abort"];
            case "sequencer":
                // Concluso a mano il primo commit, della sequenza interrotta resta solo la cartella sequencer.
                await StopOnConflictAsync(checkout, "cherry-pick", "other~1", "other");
                await sandbox.GitAsync(checkout, "commit", "--quiet", "--allow-empty", "-m", "picked");
                return ["cherry-pick", "--quit"];
            case "rebase-merge":
                Assert.AreNotEqual(0, (await sandbox.TryGitAsync(checkout, "rebase", "--exec", "exit 1", "HEAD~1")).ExitCode);
                return ["rebase", "--abort"];
            case "rebase-apply":
                await StopOnConflictAsync(checkout, "rebase", "--apply", "other");
                return ["rebase", "--abort"];
            case "BISECT_START":
                await sandbox.GitAsync(checkout, "bisect", "start");
                return ["bisect", "reset"];
            default:
                throw new ArgumentOutOfRangeException(nameof(marker), marker, null);
        }
    }

    private async Task StopOnConflictAsync(string checkout, params string[] command)
    {
        Assert.AreNotEqual(0, (await sandbox.TryGitAsync(checkout, command)).ExitCode, "A conflict was expected");
        await sandbox.GitAsync(checkout, "checkout", "--quiet", "HEAD", "--", "file.txt");
    }

    private async Task CommitAsync(string checkout, string content)
    {
        await WriteAsync(checkout, "file.txt", content + "\n");
        await sandbox.GitAsync(checkout, "add", "--", "file.txt");
        await sandbox.GitAsync(checkout, "commit", "--quiet", "-m", content);
    }

    private Task WriteAsync(string checkout, string file, string content) =>
        File.WriteAllTextAsync(Path.Combine(checkout, file), content, context.CancellationToken);

    private Task<ProcessResult> CheckAsync(string checkout) =>
        sandbox.RunAsync(PowerShell, checkout, "-NoProfile", "-NonInteractive", "-File", Script);

    private async Task AssertAcceptedAsync(string checkout)
    {
        var result = await CheckAsync(checkout);
        Assert.AreEqual(0, result.ExitCode, result.Error);
        Assert.AreEqual("", result.Output, "A clean checkout must not print anything");
    }

    private async Task AssertRejectedAsync(string checkout, string reason)
    {
        var result = await CheckAsync(checkout);
        Assert.AreNotEqual(0, result.ExitCode);
        StringAssert.Contains(result.Error, reason);
    }

    private static string FindScript()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "Deprecabile.GitGui.slnx")))
                return Path.Combine(directory.FullName, "check_checkout.ps1");
        throw new InvalidOperationException("The test suite must run inside the repository checkout.");
    }
}
