namespace Deprecabile.GitGui.GitTests;

[TestClass]
public sealed class GitEnvironmentTests(TestContext context) : IDisposable
{
    private static readonly Version Minimum = new(2, 40);
    private readonly GitSandbox sandbox = new(context.CancellationToken);

    [TestMethod]
    public async Task GitVersion_ExecutableInPath_IsSupported()
    {
        var output = (await sandbox.GitAsync(sandbox.Root, "--version")).Trim();
        // build_release.ps1 e la CI leggono questa riga dal rapporto per sapere quale git è stato provato.
        context.WriteLine($"{output} ({GitSandbox.GitPath})");

        StringAssert.StartsWith(output, "git version ");
        var parts = output["git version ".Length..].Split('.');
        Assert.IsGreaterThanOrEqualTo(Minimum, new Version(int.Parse(parts[0]), int.Parse(parts[1])));
    }

    [TestMethod]
    public async Task Repository_CreatedInTheSandbox_IgnoresThePersonalConfiguration()
    {
        var repository = Directory.CreateDirectory(Path.Combine(sandbox.Root, "repository")).FullName;
        await sandbox.GitAsync(repository, "init", "--quiet");
        await File.WriteAllTextAsync(Path.Combine(repository, "file.txt"), "content\n", context.CancellationToken);
        await sandbox.GitAsync(repository, "add", "--", "file.txt");
        await sandbox.GitAsync(repository, "commit", "--quiet", "-m", "First");

        var scopes = await sandbox.GitAsync(repository, "config", "--list", "--show-scope");
        var commit = await sandbox.GitAsync(repository, "log", "--format=%an|%ae|%at|%D|%s");

        Assert.DoesNotContain("system\t", scopes);
        Assert.AreEqual("Test Author|author@example.invalid|1767323045|HEAD -> main|First", commit.Trim());
        Assert.AreEqual(
            new DirectoryInfo(repository).FullName.Replace('\\', '/'),
            (await sandbox.GitAsync(repository, "rev-parse", "--show-toplevel")).Trim());
    }

    public void Dispose() => sandbox.Dispose();
}
