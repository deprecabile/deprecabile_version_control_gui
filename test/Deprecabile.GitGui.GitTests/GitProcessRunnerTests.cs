using System.Diagnostics;
using System.Text;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Infrastructure;

namespace Deprecabile.GitGui.GitTests;

[TestClass]
public sealed class GitProcessRunnerTests(TestContext context) : IDisposable
{
    private readonly GitSandbox sandbox = new(context.CancellationToken);

    [TestMethod]
    public async Task Read_AccentedPath_ReturnsTheOutputBytes()
    {
        var repository = await CreateRepositoryAsync();

        var result = await ReadAsync(repository, "rev-parse", "--show-toplevel");

        Assert.AreEqual(0, result.ExitCode, result.Error);
        Assert.AreEqual(repository.Replace('\\', '/') + "\n", Encoding.UTF8.GetString(result.Output.Span));
    }

    [TestMethod]
    public async Task Read_FailedCommand_ReturnsCodeAndExplanation()
    {
        var result = await ReadAsync(sandbox.Root, "rev-parse", "--verify", "--end-of-options", "missing");

        Assert.AreEqual(128, result.ExitCode);
        StringAssert.Contains(result.Error, "fatal:");
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Read_LargeOutputOnBothStreams_DoesNotBlock()
    {
        const int size = 2_000_000;
        // La shell inclusa in git riempie prima un flusso e poi l'altro: chi li leggesse in sequenza resterebbe fermo.
        var result = await ReadAsync(sandbox.Root, "-c",
            $"alias.flood=!head -c {size} /dev/zero >&2; head -c {size} /dev/zero; head -c {size} /dev/zero >&2; exit 7", "flood");

        Assert.AreEqual(7, result.ExitCode);
        Assert.AreEqual(size, result.Output.Length);
        Assert.AreEqual(2 * size, result.Error.Length);
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Read_StandardInput_IsClosed()
    {
        var result = await ReadAsync(sandbox.Root, "hash-object", "--stdin");

        // Hash del contenuto vuoto: git non ha atteso alcun dato.
        Assert.AreEqual("e69de29bb2d1d6434b8b29ae775ad8c2e48c5391\n", Encoding.UTF8.GetString(result.Output.Span));
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Read_Cancelled_TerminatesTheChildrenToo()
    {
        using var cancellation = new CancellationTokenSource();
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var watcher = new FileSystemWatcher(sandbox.Root, "child.ready");
        watcher.Created += (_, _) => ready.TrySetResult();
        watcher.EnableRaisingEvents = true;

        // Il processo nipote di git scrive il proprio identificativo di Windows, lo annuncia e resta in attesa.
        var reading = ReadAsync(sandbox.Root, cancellation.Token, "-c",
            "alias.wait=!sh -c 'cat /proc/$$/winpid > child.pid; : > child.ready; sleep 300; true'", "wait");
        try
        {
            await ready.Task.WaitAsync(context.CancellationToken);
            using var child = Process.GetProcessById(int.Parse(
                await File.ReadAllTextAsync(Path.Combine(sandbox.Root, "child.pid"), context.CancellationToken)));
            Assert.IsFalse(child.HasExited);

            await cancellation.CancelAsync();

            var error = await Assert.ThrowsAsync<OperationCanceledException>(() => reading.WaitAsync(context.CancellationToken));
            Assert.AreEqual(cancellation.Token, error.CancellationToken, "The test timed out while a child was still running");
            await child.WaitForExitAsync(context.CancellationToken);
        }
        finally
        {
            // Anche se la prova fallisce prima, nessun processo deve sopravviverle.
            await cancellation.CancelAsync();
        }
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Read_FileThatIsNotAProgram_IsNotStarted()
    {
        var broken = Path.Combine(sandbox.Root, "git.exe");
        await File.WriteAllTextAsync(broken, "not a program", context.CancellationToken);

        var outcome = await CreateRunner().ReadAsync(new GitProcessRequest(broken, ["--version"], sandbox.Root), context.CancellationToken);

        Assert.IsInstanceOfType<GitProcessNotStarted>(outcome);
    }

    [TestMethod]
    public async Task Read_HostileEnvironment_IsReplacedByTheControlledOne()
    {
        string[] names = ["GIT_TERMINAL_PROMPT", "GIT_ASKPASS", "GIT_EDITOR", "GIT_SEQUENCE_EDITOR", "GIT_ALLOW_PROTOCOL",
            "GIT_LITERAL_PATHSPECS", "LC_ALL", "GIT_OPTIONAL_LOCKS", "GIT_LFS_SKIP_SMUDGE"];
        var inherited = sandbox.CreateEnvironment();
        foreach (var name in names) inherited[name] = "hostile";

        var result = await ReadAsync(inherited, sandbox.Root, context.CancellationToken, "-c", "alias.print-environment=!env", "print-environment");

        Assert.AreEqual(0, result.ExitCode, result.Error);
        var variables = Encoding.UTF8.GetString(result.Output.Span).Split('\n');
        Assert.Contains("GIT_EDITOR=:", variables);
        Assert.Contains("LC_ALL=C", variables);
        Assert.IsEmpty(variables.Where(variable => variable.Contains("hostile")));
    }

    [TestMethod]
    public async Task Read_PersonalEditors_AreNeverStarted()
    {
        var repository = await CreateRepositoryAsync();
        await sandbox.ConfigureAsync("core.editor", "echo started >> core-editor.txt; true");
        await sandbox.ConfigureAsync("sequence.editor", "echo started >> sequence-editor.txt; true");
        await sandbox.GitAsync(repository, "commit", "--quiet", "--allow-empty", "-m", "First");
        await sandbox.GitAsync(repository, "commit", "--quiet", "--allow-empty", "-m", "Second");

        var amend = await ReadAsync(repository, "commit", "--amend", "--allow-empty");
        var rebase = await ReadAsync(repository, "rebase", "--interactive", "--keep-empty", "--root");

        Assert.AreEqual(0, amend.ExitCode, amend.Error);
        Assert.AreEqual(0, rebase.ExitCode, rebase.Error);
        Assert.IsEmpty(Directory.GetFiles(repository, "*-editor.txt"));
    }

    [TestMethod]
    [Requirement("BR-41")]
    [DataRow("ssh://git@host.invalid/repository.git")]
    [DataRow("git@host.invalid:repository.git")]
    public async Task Read_SshRemote_IsRefusedWithoutConnecting(string url)
    {
        await sandbox.ConfigureAsync("protocol.ssh.allow", "always");
        await sandbox.ConfigureAsync("core.sshCommand", "echo started >> ssh.txt; false");
        var inherited = sandbox.CreateEnvironment();
        inherited["GIT_ALLOW_PROTOCOL"] = "ssh";

        var result = await ReadAsync(inherited, sandbox.Root, context.CancellationToken, "ls-remote", "--end-of-options", url);

        Assert.AreEqual(128, result.ExitCode);
        StringAssert.Contains(result.Error, "transport 'ssh' not allowed");
        Assert.IsFalse(File.Exists(Path.Combine(sandbox.Root, "ssh.txt")));
    }

    [TestMethod]
    public async Task Read_RecurseConfiguredForSubmodules_StaysInTheRepository()
    {
        var library = await CreateRepositoryAsync("library");
        await CommitFileAsync(library, "inner.txt");
        var repository = await CreateRepositoryAsync();
        await CommitFileAsync(repository, "outer.txt");
        await sandbox.GitAsync(repository, "-c", "protocol.file.allow=always", "submodule", "--quiet", "add", library, "library");
        await sandbox.ConfigureAsync("submodule.recurse", "true");
        // Senza le opzioni forzate la configurazione estende davvero la ricerca al submodule.
        StringAssert.Contains(await sandbox.GitAsync(repository, "grep", "--name-only", "needle"), "library/inner.txt");

        var result = await ReadAsync(repository, "grep", "--name-only", "needle");

        Assert.AreEqual("outer.txt\n", Encoding.UTF8.GetString(result.Output.Span));
    }

    public void Dispose() => sandbox.Dispose();

    private GitProcessRunner CreateRunner() => new(sandbox.CreateEnvironment());

    private Task<GitProcessExited> ReadAsync(string directory, params string[] command) =>
        ReadAsync(directory, context.CancellationToken, command);

    private Task<GitProcessExited> ReadAsync(string directory, CancellationToken cancellation, params string[] command) =>
        ReadAsync(sandbox.CreateEnvironment(), directory, cancellation, command);

    private static async Task<GitProcessExited> ReadAsync(
        Dictionary<string, string> inherited, string directory, CancellationToken cancellation, params string[] command) =>
        (GitProcessExited)await new GitProcessRunner(inherited).ReadAsync(
            new GitProcessRequest(GitSandbox.GitPath, ForcedGitOptions.Apply(command), directory), cancellation);

    private async Task<string> CreateRepositoryAsync(string name = "repository")
    {
        var repository = Directory.CreateDirectory(Path.Combine(sandbox.Root, name)).FullName;
        await sandbox.GitAsync(repository, "init", "--quiet");
        return repository;
    }

    private async Task CommitFileAsync(string repository, string file)
    {
        await File.WriteAllTextAsync(Path.Combine(repository, file), "needle\n", context.CancellationToken);
        await sandbox.GitAsync(repository, "add", "--", file);
        await sandbox.GitAsync(repository, "commit", "--quiet", "-m", file);
    }
}
