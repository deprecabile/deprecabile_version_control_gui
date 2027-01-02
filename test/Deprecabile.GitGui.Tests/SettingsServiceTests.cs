using System.Text;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class SettingsServiceTests(TestContext context)
{
    private static readonly UserSettings Custom = new(@"D:\dev", 20, 50, true);
    private static readonly string DefaultText = Text(UserSettings.Default);

    [TestMethod]
    [Requirement("UI-14")]
    public async Task Load_FirstStart_CreatesTheCompleteFile()
    {
        var store = new FakeSettingsStore();

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(DefaultText, store.Content);
        Assert.AreEqual(UserSettings.Default, service.Current);
        Assert.IsEmpty(notices);
    }

    [TestMethod]
    [Requirement("UI-14")]
    public async Task Load_FileCreatedMeanwhileByAnotherProcess_UsesIt()
    {
        var store = new FakeSettingsStore { CreatedByAnotherProcess = Text(Custom) };

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(Custom, service.Current);
        Assert.AreEqual(Text(Custom), store.Content);
        Assert.IsEmpty(notices);
    }

    [TestMethod]
    [Requirement("UI-10")]
    public async Task Load_SavedSettings_AreFoundAndNotRewritten()
    {
        var store = new FakeSettingsStore(Text(Custom));

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(Custom, service.Current);
        Assert.AreEqual(0, store.Writes);
        Assert.IsEmpty(notices);
    }

    [TestMethod]
    [Requirement("UI-15")]
    public async Task Load_InvalidValue_IsReportedAndTheFileStaysAsItIs()
    {
        const string content = """{"recentRepositories": 0, "wordWrap": true}""";
        var store = new FakeSettingsStore(content);

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(UserSettings.Default with { WordWrap = true }, service.Current);
        Assert.AreSequenceEqual([new SettingReplaced("recentRepositories", "10")], notices);
        Assert.AreEqual(content, store.Content);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Load_UnreadableContent_IsKeptInACopyAndReplacedByTheDefaults()
    {
        var store = new FakeSettingsStore("{ broken");

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(UserSettings.Default, service.Current);
        Assert.AreEqual("{ broken", store.Copy);
        Assert.AreEqual(DefaultText, store.Content);
        Assert.AreSequenceEqual([new SettingsUnreadable(FakeSettingsStore.CopyPath)], notices);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Load_UnreadableContentThatCannotBeCopied_IsLeftUntouched()
    {
        var store = new FakeSettingsStore("{ broken") { CopyError = 32 };

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(UserSettings.Default, service.Current);
        Assert.AreEqual("{ broken", store.Content);
        Assert.AreSequenceEqual([new SettingsUntouched(32)], notices);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Load_InaccessibleFile_StartsWithTheDefaultsAndLeavesItUntouched()
    {
        var store = new FakeSettingsStore(Text(Custom)) { ReadError = 5 };

        var (service, notices) = await LoadAsync(store);

        Assert.AreEqual(UserSettings.Default, service.Current);
        Assert.AreEqual(Text(Custom), store.Content);
        Assert.IsNull(store.Copy);
        Assert.AreSequenceEqual([new SettingsUntouched(5)], notices);
    }

    [TestMethod]
    public async Task Load_FileThatCannotBeCreated_IsReported() => Assert.AreSequenceEqual(
        [new SettingsNotWritten(5)], (await LoadAsync(new FakeSettingsStore { WriteError = 5 })).Notices);

    [TestMethod]
    [Requirement("UI-14")]
    public async Task Load_SecondWindow_SharesTheSettingsWithoutReadingTheFileAgain()
    {
        var store = new FakeSettingsStore("""{"recentRepositories": 0}""");
        var (service, _) = await LoadAsync(store);

        var second = await service.LoadAsync(context.CancellationToken);

        Assert.AreEqual(1, store.Reads);
        Assert.IsEmpty(second);
    }

    [TestMethod]
    [Requirement("UI-10")]
    public async Task Save_NewSettings_AreWrittenAndBecomeCurrent()
    {
        var store = new FakeSettingsStore(DefaultText);
        var (service, _) = await LoadAsync(store);

        Assert.AreEqual(new SettingsSaved(CopyPath: null), await service.SaveAsync(Custom, context.CancellationToken));

        Assert.AreEqual(Custom, service.Current);
        Assert.AreEqual(Text(Custom), store.Content);
        Assert.AreEqual(Custom, (await LoadAsync(store)).Service.Current, "The next start must find them");
    }

    [TestMethod]
    public async Task Save_Failure_KeepsTheCurrentSettings()
    {
        var store = new FakeSettingsStore(DefaultText);
        var (service, _) = await LoadAsync(store);
        store.WriteError = 32;

        Assert.AreEqual(new SettingsNotSaved(32), await service.SaveAsync(Custom, context.CancellationToken));

        Assert.AreEqual(UserSettings.Default, service.Current);
        Assert.AreEqual(DefaultText, store.Content);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Save_OverAFileThatWasNeverRead_KeepsACopyOnce()
    {
        var store = new FakeSettingsStore(Text(Custom)) { ReadError = 32 };
        var (service, _) = await LoadAsync(store);
        var changed = UserSettings.Default with { WordWrap = true };

        Assert.AreEqual(new SettingsSaved(FakeSettingsStore.CopyPath), await service.SaveAsync(changed, context.CancellationToken));
        Assert.AreEqual(new SettingsSaved(CopyPath: null),
            await service.SaveAsync(changed with { RecentRepositories = 3 }, context.CancellationToken));

        Assert.AreEqual(Text(Custom), store.Copy);
        Assert.AreEqual(Text(changed with { RecentRepositories = 3 }), store.Content);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Save_OverAFileThatWasNeverRead_WhenWritingFails_LeavesItInPlace()
    {
        var store = new FakeSettingsStore(Text(Custom)) { ReadError = 32 };
        var (service, _) = await LoadAsync(store);
        store.WriteError = 112;

        Assert.AreEqual(new SettingsNotSaved(112), await service.SaveAsync(UserSettings.Default, context.CancellationToken));

        Assert.AreEqual(Text(Custom), store.Content);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Load_UnreadableContentWhenWritingFails_ReportsBothAndLeavesItInPlace()
    {
        var store = new FakeSettingsStore("{ broken") { WriteError = 5 };

        var (_, notices) = await LoadAsync(store);

        Assert.AreSequenceEqual([new SettingsUnreadable(FakeSettingsStore.CopyPath), new SettingsNotWritten(5)], notices);
        Assert.AreEqual("{ broken", store.Content);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Save_OverAFileThatCannotBeCopied_FailsAndLeavesItUntouched()
    {
        var store = new FakeSettingsStore("{ broken") { CopyError = 32 };
        var (service, _) = await LoadAsync(store);

        Assert.AreEqual(new SettingsNotSaved(32), await service.SaveAsync(Custom, context.CancellationToken));

        Assert.AreEqual("{ broken", store.Content);
    }

    [TestMethod]
    public async Task Save_TwoWindowsTogether_WritesOneAtATimeAndTheLastWins()
    {
        var store = new FakeSettingsStore(DefaultText);
        var (service, _) = await LoadAsync(store);
        store.WriteGate = new TaskCompletionSource();

        var first = service.SaveAsync(Custom, context.CancellationToken);
        var second = service.SaveAsync(Custom with { RecentRepositories = 3 }, context.CancellationToken);
        store.WriteGate.SetResult();
        await Task.WhenAll(first, second);

        Assert.AreEqual(3, service.Current.RecentRepositories);
        Assert.AreEqual(Text(service.Current), store.Content);
    }

    private static string Text(UserSettings settings) => Encoding.UTF8.GetString(SettingsDocument.Write(settings));

    private async Task<(SettingsService Service, List<ISettingsNotice> Notices)> LoadAsync(FakeSettingsStore store)
    {
        var service = new SettingsService(store);
        return (service, [.. await service.LoadAsync(context.CancellationToken)]);
    }
}
