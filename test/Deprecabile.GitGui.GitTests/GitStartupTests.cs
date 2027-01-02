using Deprecabile.GitGui.Composition;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.GitTests;

/// <summary>Il controllo all'avvio, dal ViewModel al programma su disco.</summary>
[TestClass]
public sealed class GitStartupTests(TestContext context) : IDisposable
{
    private readonly GitSandbox sandbox = new(context.CancellationToken);

    [TestMethod]
    [Requirement("UI-01")]
    public async Task Check_GitInThePath_IsReady()
    {
        var version = (await sandbox.GitAsync(sandbox.Root, "--version")).Trim()["git version ".Length..];

        var status = await CheckAsync(Path.GetDirectoryName(GitSandbox.GitPath)!);

        Assert.IsTrue(status.IsReady, status.Details);
        Assert.AreEqual($"Git {version}", status.Summary);
    }

    // La cartella corrente appartiene all'intero processo: nessun altro test deve girare insieme a questo.
    [TestMethod]
    [DoNotParallelize]
    [Requirement("UI-01")]
    public async Task Check_FakeGitInTheUntrustedCurrentDirectory_IsIgnored()
    {
        await PlantFakeGitAsync();
        var previous = Environment.CurrentDirectory;
        Environment.CurrentDirectory = sandbox.Root;
        try
        {
            var status = await CheckAsync($".;;{Path.GetDirectoryName(GitSandbox.GitPath)}");

            Assert.IsTrue(status.IsReady, status.Details);
        }
        finally
        {
            Environment.CurrentDirectory = previous;
        }
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_FolderWithoutGit_IsNotFound()
    {
        var status = await CheckAsync(sandbox.Root);

        Assert.IsFalse(status.IsReady);
        Assert.AreEqual("Git was not found", status.Summary);
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_FileThatIsNotAProgram_CouldNotBeStarted()
    {
        var fake = await PlantFakeGitAsync();

        var status = await CheckAsync(sandbox.Root);

        Assert.AreEqual("Git could not be started", status.Summary);
        StringAssert.Contains(status.Details, fake);
    }

    public void Dispose() => sandbox.Dispose();

    private async Task<string> PlantFakeGitAsync()
    {
        var fake = Path.Combine(sandbox.Root, "git.exe");
        await File.WriteAllTextAsync(fake, "not a program", context.CancellationToken);
        return fake;
    }

    private async Task<GitStatusViewModel> CheckAsync(string path)
    {
        var environment = sandbox.CreateEnvironment();
        environment["PATH"] = path;
        var status = new ViewModelFactory(new ImmediateDispatcher(), environment).CreateMainWindow().Git;
        await status.CheckAsync(context.CancellationToken);
        return status;
    }

    private sealed class ImmediateDispatcher : IUiDispatcher
    {
        public Task InvokeAsync(Action action)
        {
            action();
            return Task.CompletedTask;
        }
    }
}
