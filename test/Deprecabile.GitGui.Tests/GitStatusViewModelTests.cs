using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Presentation;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

/// <summary>Le risposte di git sono sintetiche: l'output reale è provato da GitVersionTests e dalla suite GitTests.</summary>
[TestClass]
public sealed class GitStatusViewModelTests(TestContext context)
{
    private readonly FakeUiDispatcher dispatcher = new();
    private readonly FakeClock clock = new();

    [TestMethod]
    [Requirement("UI-01")]
    public void Status_BeforeTheCheck_IsPendingAndNotReady()
    {
        var status = Create(FakeGit.Answering("git version 2.56.1\n"));

        Assert.AreEqual("Checking Git…", status.Summary);
        Assert.AreEqual("", status.Details);
        Assert.IsFalse(status.IsReady);
        Assert.IsFalse(status.HasProblem);
    }

    [TestMethod]
    [Requirement("UI-01")]
    public async Task Check_SupportedGit_IsReadyAndShowsTheVersion()
    {
        var status = await CheckAsync(FakeGit.Answering("git version 2.56.1.windows.2\n"));

        Assert.IsTrue(status.IsReady);
        Assert.IsFalse(status.HasProblem);
        Assert.AreEqual("Git 2.56.1.windows.2", status.Summary);
        Assert.AreEqual("", status.Details);
    }

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_MissingGit_ExplainsHowToGetIt() => AssertProblem(await CheckAsync(new FakeGit(path: null)),
        "Git was not found",
        "No folder in the PATH contains git.exe. Install Git 2.40 or later, make sure its folder is in the PATH, then restart the application.");

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_GitThatDoesNotStart_ShowsPathAndErrorCode() => AssertProblem(
        await CheckAsync(new FakeGit(FakeGit.Path, new GitProcessNotStarted(193))),
        "Git could not be started",
        $"Windows could not run {FakeGit.Path} (error 193). Repair or reinstall Git 2.40 or later, then restart the application.");

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_OldGit_ShowsFoundAndRequiredVersions() => AssertProblem(
        await CheckAsync(FakeGit.Answering("git version 2.39.5.windows.1\n")),
        "Git is too old",
        $"{FakeGit.Path} is version 2.39.5.windows.1. Install Git 2.40 or later, then restart the application.");

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_UnexpectedAnswer_ShowsIt() => AssertProblem(
        await CheckAsync(new FakeGit(FakeGit.Path, FakeGit.Exited(3, "", "fatal: broken\n"))),
        "Git did not report its version",
        $"{FakeGit.Path} --version ended with code 3 and answered: fatal: broken\nRepair or reinstall Git 2.40 or later, then restart the application.");

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_NoAnswer_SaysSo() => StringAssert.Contains(
        (await CheckAsync(FakeGit.Answering(""))).Details, "--version ended with code 0 and answered nothing.\n");

    [TestMethod]
    [Requirement("UI-02")]
    public async Task Check_GitThatNeverAnswers_SaysSo()
    {
        var status = Create(FakeGit.Hanging());
        var checking = status.CheckAsync(context.CancellationToken);
        clock.Elapse();
        await checking;

        AssertProblem(status, "Git is not responding",
            $"{FakeGit.Path} did not answer in time. Repair or reinstall Git 2.40 or later, then restart the application.");
    }

    [TestMethod]
    public async Task Check_Result_IsPublishedOnTheUiThread()
    {
        var status = Create(FakeGit.Answering("git version 2.56.1\n"));
        List<string?> outside = [], changed = [];
        status.PropertyChanged += (_, change) => (dispatcher.IsRunning ? changed : outside).Add(change.PropertyName);

        await status.CheckAsync(context.CancellationToken);

        Assert.IsEmpty(outside);
        Assert.Contains(nameof(status.IsReady), changed);
        Assert.Contains(nameof(status.Summary), changed);
    }

    [TestMethod]
    public async Task Check_Cancelled_ThrowsAndLeavesTheStatusPending()
    {
        var status = Create(FakeGit.Answering("git version 2.56.1\n"));

        await Assert.ThrowsAsync<OperationCanceledException>(() => status.CheckAsync(new CancellationToken(canceled: true)));

        Assert.IsFalse(status.IsReady);
        Assert.AreEqual("Checking Git…", status.Summary);
    }

    private GitStatusViewModel Create(FakeGit git) => new(new GitStartupCheck(git, git, clock), dispatcher);

    private async Task<GitStatusViewModel> CheckAsync(FakeGit git)
    {
        var status = Create(git);
        await status.CheckAsync(context.CancellationToken);
        return status;
    }

    private static void AssertProblem(GitStatusViewModel status, string summary, string details)
    {
        Assert.IsFalse(status.IsReady);
        Assert.IsTrue(status.HasProblem);
        Assert.AreEqual(summary, status.Summary);
        Assert.AreEqual(details, status.Details);
    }
}
