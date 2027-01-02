using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class GitStartupCheckTests(TestContext context)
{
    [TestMethod]
    [Requirement("UI-01")]
    public async Task Run_SupportedVersion_IsReadyWithTheLocatedExecutable() => Assert.AreEqual(
        new GitReady(FakeGit.Path, new GitVersion(2, 40, "2.40.0.windows.1")),
        await RunAsync(FakeGit.Answering("git version 2.40.0.windows.1\n")));

    [TestMethod]
    [Requirement("UI-01")]
    public async Task Run_LocatedExecutable_IsAskedForItsVersionOutsideTheCurrentDirectory()
    {
        var git = FakeGit.Answering("git version 2.56.1\n");

        await RunAsync(git);

        var request = git.Requests.Single();
        Assert.AreEqual(FakeGit.Path, request.Executable);
        Assert.AreEqual("--version", request.Arguments[^1]);
        Assert.AreEqual(Environment.SystemDirectory, request.WorkingDirectory);
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Run_WithoutGit_IsNotFoundAndStartsNothing() =>
        Assert.AreEqual(new GitNotFound(), await RunAsync(new FakeGit(path: null)));

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Run_ExecutableThatDoesNotStart_IsNotRunnable() => Assert.AreEqual(
        new GitNotRunnable(FakeGit.Path, 193), await RunAsync(new FakeGit(FakeGit.Path, new GitProcessNotStarted(193))));

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Run_VersionBelowTheMinimum_IsTooOld() => Assert.AreEqual(
        new GitTooOld(FakeGit.Path, new GitVersion(2, 39, "2.39.5")),
        await RunAsync(FakeGit.Answering("git version 2.39.5\n")));

    [TestMethod]
    [Requirement("UI-02")]
    [DataRow(0, "\n  hello  \nworld\n", "", "hello", DisplayName = "Another program")]
    [DataRow(0, "", "", "", DisplayName = "No output")]
    [DataRow(127, "", "git: error while loading shared libraries\n", "git: error while loading shared libraries", DisplayName = "Failure")]
    [DataRow(1, "git version 2.56.1\n", "fatal: broken\n", "fatal: broken", DisplayName = "Version with a failure")]
    public async Task Run_UnexpectedAnswer_IsNotRecognizedWithItsFirstLine(int code, string output, string error, string response) =>
        Assert.AreEqual(new GitNotRecognized(FakeGit.Path, code, response),
            await RunAsync(new FakeGit(FakeGit.Path, FakeGit.Exited(code, output, error))));

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Run_VeryLongAnswer_IsShortened()
    {
        var result = (GitNotRecognized)await RunAsync(FakeGit.Answering(new string('x', 100_000)));

        Assert.AreEqual(new string('x', 200) + "…", result.Response);
    }

    [TestMethod]
    public void Apply_AnyCommand_PutsTheForcedOptionsFirst() => Assert.AreSequenceEqual(
        ["-c", "protocol.ssh.allow=never", "-c", "submodule.recurse=false", "status", "-z"],
        ForcedGitOptions.Apply("status", "-z").ToList());

    private Task<IGitAvailability> RunAsync(FakeGit git) =>
        new GitStartupCheck(git, git).RunAsync(context.CancellationToken);
}
