using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Presentation;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class HomeViewModelTests(TestContext context)
{
    private readonly FakeUiDispatcher dispatcher = new();
    private readonly FakeSettingsDialog dialog = new();

    [TestMethod]
    [Requirement("HOME-01")]
    public void MainWindow_WhenOpened_ShowsTheHome()
    {
        var home = Create(new FakeSettingsStore());

        Assert.AreSame(home, new MainWindowViewModel(home).Home);
    }

    [TestMethod]
    [Requirement("HOME-01")]
    public async Task Start_ValidSettings_ChecksGitAndShowsNoWarnings()
    {
        var home = await StartAsync(new FakeSettingsStore());

        Assert.IsTrue(home.Git.IsReady);
        Assert.IsEmpty(home.Warnings);
    }

    [TestMethod]
    [Requirement("UI-13")]
    public async Task OpenSettings_AfterLoading_ShowsTheStoredValues()
    {
        var home = Create(new FakeSettingsStore("""{"recentRepositories": 20}"""));
        Assert.IsFalse(home.OpenSettingsCommand.CanExecute(null));
        var enabled = false;
        home.OpenSettingsCommand.CanExecuteChanged += (_, _) => enabled = home.OpenSettingsCommand.CanExecute(null);

        await home.StartAsync(context.CancellationToken);
        home.OpenSettingsCommand.Execute(null);

        Assert.IsTrue(enabled);
        Assert.AreEqual("20", dialog.Shown.Single().RecentRepositories);
    }

    [TestMethod]
    [Requirement("UI-13")]
    public async Task OpenSettings_WithoutGit_IsStillAvailable()
    {
        var home = await StartAsync(new FakeSettingsStore(), new FakeGit(path: null));

        Assert.IsTrue(home.OpenSettingsCommand.CanExecute(null));
    }

    [TestMethod]
    [Requirement("UI-15")]
    public async Task Start_InvalidValue_NamesItAndTheDefaultInUse() => await AssertWarningAsync(
        new FakeSettingsStore("""{"recentRepositories": 0}"""),
        @"The value of ""recentRepositories"" in C:\profile\settings.json is not valid. The default, 10, is used instead.");

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Start_UnreadableFile_SaysWhereTheCopyIs() => await AssertWarningAsync(
        new FakeSettingsStore("{ broken"),
        @"C:\profile\settings.json could not be understood, so the default settings are used. The original file was kept as C:\profile\settings.unreadable.json.");

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Start_InaccessibleFile_SaysItWasNotChanged() => await AssertWarningAsync(
        new FakeSettingsStore("{}") { ReadError = 32 },
        @"C:\profile\settings.json could not be read (Windows error 32), so the default settings are used. The file was not changed.");

    [TestMethod]
    public async Task Start_FileThatCannotBeWritten_SaysSo() => await AssertWarningAsync(
        new FakeSettingsStore { WriteError = 5 },
        @"C:\profile\settings.json could not be written (Windows error 5). The default settings are used.");

    [TestMethod]
    [Requirement("UI-15")]
    public async Task Dismiss_OneWarning_KeepsTheOthers()
    {
        var home = await StartAsync(new FakeSettingsStore("""{"recentRepositories": 0, "wordWrap": 1}"""));
        Assert.HasCount(2, home.Warnings);
        var other = home.Warnings[1];

        home.Warnings[0].DismissCommand.Execute(null);

        Assert.AreSame(other, home.Warnings.Single());
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task SaveSettings_OverAFileThatWasNeverRead_ReplacesTheWarningWithTheCopy()
    {
        var home = await StartAsync(new FakeSettingsStore("{}") { ReadError = 32 });
        home.OpenSettingsCommand.Execute(null);

        await dialog.Shown.Single().SaveCommand.ExecuteAsync();

        Assert.AreEqual(@"C:\profile\settings.json was replaced with the saved settings. The previous file was kept as C:\profile\settings.unreadable.json.",
            home.Warnings.Single().Message);
    }

    [TestMethod]
    [Requirement("UI-20")]
    public async Task SaveSettings_AfterAnotherWarning_KeepsItUntilDismissed()
    {
        var home = await StartAsync(new FakeSettingsStore("{ broken"));
        var warning = home.Warnings.Single();
        home.OpenSettingsCommand.Execute(null);

        await dialog.Shown.Single().SaveCommand.ExecuteAsync();

        Assert.AreSame(warning, home.Warnings.Single());
    }

    [TestMethod]
    public async Task Start_Warnings_ArePublishedOnTheUiThread()
    {
        var home = Create(new FakeSettingsStore("{ broken"));
        List<bool> onUiThread = [];
        ((System.Collections.Specialized.INotifyCollectionChanged)home.Warnings).CollectionChanged +=
            (_, _) => onUiThread.Add(dispatcher.IsRunning);

        await home.StartAsync(context.CancellationToken);

        Assert.AreSequenceEqual([true], onUiThread);
    }

    private async Task AssertWarningAsync(FakeSettingsStore store, string message) =>
        Assert.AreEqual(message, (await StartAsync(store)).Warnings.Single().Message);

    private async Task<HomeViewModel> StartAsync(FakeSettingsStore store, FakeGit? git = null)
    {
        var home = Create(store, git);
        await home.StartAsync(context.CancellationToken);
        return home;
    }

    private HomeViewModel Create(FakeSettingsStore store, FakeGit? git = null)
    {
        git ??= FakeGit.Answering("git version 2.56.1\n");
        var service = new SettingsService(store);
        return new HomeViewModel(new GitStatusViewModel(new GitStartupCheck(git, git, new FakeClock()), dispatcher),
            service, () => new SettingsViewModel(service, dispatcher), dialog, dispatcher);
    }
}
