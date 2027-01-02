using Deprecabile.GitGui.Infrastructure;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class GitLocatorTests(TestContext context)
{
    private readonly List<string> probed = [];

    [TestMethod]
    [Requirement("UI-01")]
    public async Task Find_SeveralDirectories_ReturnsTheFirstMatch() => Assert.AreEqual(@"C:\second\git.exe",
        await FindAsync(@"C:\first;C:\second;C:\third", @"C:\second\git.exe", @"C:\third\git.exe"));

    [TestMethod]
    [Requirement("UI-01")]
    [DataRow("\"C:\\Program Files\\Git\"")]
    [DataRow(@"  C:\Program Files\Git  ")]
    [DataRow(@"C:\Program Files\Git\")]
    public async Task Find_DecoratedDirectory_IsUnderstood(string entry) => Assert.AreEqual(@"C:\Program Files\Git\git.exe",
        await FindAsync(entry, @"C:\Program Files\Git\git.exe"));

    [TestMethod]
    [Requirement("UI-02")]
    [DataRow("")]
    [DataRow(";;")]
    [DataRow("\"\"")]
    [DataRow(".")]
    [DataRow("tools")]
    [DataRow(@"..\tools")]
    [DataRow(@"\tools")]
    [DataRow("C:tools")]
    public async Task Find_WithoutAbsoluteDirectories_ProbesNothing(string path)
    {
        Assert.IsNull(await FindAsync(path));
        Assert.IsEmpty(probed);
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Find_NoDirectoryContainsGit_ReturnsNothing() =>
        Assert.IsNull(await FindAsync(@"C:\first;D:\second", @"E:\git.exe"));

    [TestMethod]
    public async Task Find_Cancelled_Throws() => await Assert.ThrowsAsync<OperationCanceledException>(
        () => new GitLocator(@"C:\first", _ => true).FindAsync(new CancellationToken(canceled: true)));

    private Task<string?> FindAsync(string path, params string[] existing) => new GitLocator(path, file =>
    {
        probed.Add(file);
        return existing.Contains(file);
    }).FindAsync(context.CancellationToken);
}
