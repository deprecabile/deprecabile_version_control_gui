using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Presentation;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class SettingsViewModelTests(TestContext context)
{
    private readonly FakeUiDispatcher dispatcher = new();
    private readonly FakeSettingsStore store = new("""
        {"initialFolder": "D:/dev", "recentRepositories": 20, "largeFileThresholdMB": 50, "wordWrap": true}
        """);

    [TestMethod]
    [Requirement("UI-13")]
    [Requirement("UI-22")]
    public async Task Open_CurrentSettings_AreShown()
    {
        var (settings, _) = await OpenAsync();

        Assert.AreEqual("D:/dev", settings.InitialFolder);
        Assert.AreEqual("20", settings.RecentRepositories);
        Assert.AreEqual("50", settings.LargeFileThreshold);
        Assert.IsTrue(settings.WordWrap);
        Assert.IsTrue(settings.SaveCommand.CanExecute(null));
    }

    [TestMethod]
    [Requirement("UI-13")]
    public async Task Save_ValidChanges_AreStoredAndReported()
    {
        var (settings, service) = await OpenAsync();
        var saved = 0;
        settings.Saved += (_, _) => saved++;
        settings.InitialFolder = @"E:\lavoro";
        settings.RecentRepositories = " 7 ";
        settings.LargeFileThreshold = "100";
        settings.WordWrap = false;

        await settings.SaveCommand.ExecuteAsync();

        Assert.AreEqual(new UserSettings(@"E:\lavoro", 7, 100, false), service.Current);
        Assert.AreEqual(1, saved);
    }

    [TestMethod]
    [Requirement("UI-13")]
    public async Task Change_WithoutSaving_AltersNothing()
    {
        var (settings, service) = await OpenAsync();

        settings.RecentRepositories = "7";

        Assert.AreEqual(20, service.Current.RecentRepositories);
        Assert.AreEqual(0, store.Writes);
    }

    [TestMethod]
    [Requirement("UI-22")]
    [DataRow("")]
    [DataRow("0")]
    [DataRow("51")]
    [DataRow("-1")]
    [DataRow("2.5")]
    [DataRow("ten")]
    public async Task RecentRepositories_InvalidText_IsExplainedAndCannotBeSaved(string text)
    {
        var (settings, _) = await OpenAsync();
        List<string?> changed = [];
        settings.PropertyChanged += (_, change) => changed.Add(change.PropertyName);

        settings.RecentRepositories = text;

        Assert.AreEqual("Enter a whole number from 1 to 50.", settings.RecentRepositoriesError);
        Assert.Contains(nameof(settings.RecentRepositoriesError), changed);
        await AssertCannotSaveAsync(settings);
    }

    [TestMethod]
    [Requirement("UI-22")]
    public async Task LargeFileThreshold_OutOfRange_IsExplainedAndCannotBeSaved()
    {
        var (settings, _) = await OpenAsync();

        settings.LargeFileThreshold = "101";

        Assert.AreEqual("Enter a whole number from 1 to 100.", settings.LargeFileThresholdError);
        await AssertCannotSaveAsync(settings);
    }

    [TestMethod]
    [Requirement("UI-22")]
    public async Task InitialFolder_RelativePath_IsExplainedAndCannotBeSaved()
    {
        var (settings, _) = await OpenAsync();

        settings.InitialFolder = "dev";

        Assert.AreEqual("Enter the full path of a folder, such as C:/dev.", settings.InitialFolderError);
        await AssertCannotSaveAsync(settings);
    }

    [TestMethod]
    public async Task InvalidValue_Corrected_CanBeSavedAgain()
    {
        var (settings, _) = await OpenAsync();
        var notifications = 0;
        settings.SaveCommand.CanExecuteChanged += (_, _) => notifications++;

        settings.InitialFolder = "dev";
        settings.InitialFolder = "C:/dev";

        Assert.AreEqual("", settings.InitialFolderError);
        Assert.IsTrue(settings.SaveCommand.CanExecute(null));
        Assert.AreEqual(2, notifications);
    }

    [TestMethod]
    public async Task Save_Failure_IsExplainedAndKeepsTheInput()
    {
        var (settings, _) = await OpenAsync();
        var saved = false;
        settings.Saved += (_, _) => saved = true;
        settings.RecentRepositories = "7";
        store.WriteError = 32;

        await settings.SaveCommand.ExecuteAsync();

        Assert.AreEqual($"The settings could not be saved to {store.Location} (Windows error 32).", settings.SaveError);
        Assert.AreEqual("7", settings.RecentRepositories);
        Assert.IsFalse(saved);

        store.WriteError = null;
        await settings.SaveCommand.ExecuteAsync();

        Assert.AreEqual("", settings.SaveError);
        Assert.IsTrue(saved);
    }

    [TestMethod]
    public async Task Save_Outcome_IsPublishedOnTheUiThread()
    {
        var (settings, _) = await OpenAsync();
        List<bool> onUiThread = [];
        settings.Saved += (_, _) => onUiThread.Add(dispatcher.IsRunning);
        settings.PropertyChanged += (_, _) => onUiThread.Add(dispatcher.IsRunning);

        store.WriteError = 32;
        await settings.SaveCommand.ExecuteAsync();
        store.WriteError = null;
        await settings.SaveCommand.ExecuteAsync();

        // Errore comparso, errore tolto, salvataggio riuscito.
        Assert.AreSequenceEqual([true, true, true], onUiThread);
    }

    private async Task AssertCannotSaveAsync(SettingsViewModel settings)
    {
        Assert.IsFalse(settings.SaveCommand.CanExecute(null));
        await settings.SaveCommand.ExecuteAsync();
        Assert.AreEqual(0, store.Writes);
    }

    private async Task<(SettingsViewModel, SettingsService)> OpenAsync()
    {
        var service = new SettingsService(store);
        await service.LoadAsync(context.CancellationToken);
        return (new SettingsViewModel(service, dispatcher), service);
    }
}
