using System.Buffers;
using System.Text;
using Deprecabile.GitGui.Composition;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Infrastructure;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.GitTests;

/// <summary><c>settings.json</c> su disco. Sta in questa suite perché l'altra non scrive file.</summary>
[TestClass]
public sealed class SettingsFileTests(TestContext context) : IDisposable
{
    private static readonly byte[] Old = Encoding.UTF8.GetBytes("old content");
    private static readonly byte[] New = Encoding.UTF8.GetBytes("new");
    private readonly GitSandbox sandbox = new(context.CancellationToken);

    private string Folder => Path.Combine(sandbox.Root, "DeprecabileVersionControlGui");

    private string FilePath => Path.Combine(Folder, "settings.json");

    [TestMethod]
    [Requirement("UI-10")]
    public async Task Settings_ChangedByTheUser_AreFoundAtTheNextStart()
    {
        var first = await StartAsync();
        Assert.IsTrue(File.Exists(FilePath), "The first start must create the file");
        var settings = first.CreateSettings();
        settings.InitialFolder = sandbox.Root;
        settings.WordWrap = true;
        await settings.SaveCommand.ExecuteAsync();
        Assert.AreEqual("", settings.SaveError);

        var reopened = (await StartAsync()).CreateSettings();

        Assert.AreEqual(sandbox.Root.Replace('\\', '/'), reopened.InitialFolder);
        Assert.IsTrue(reopened.WordWrap);
        Assert.AreSequenceEqual([FilePath], Directory.GetFiles(Folder));
    }

    [TestMethod]
    [Requirement("UI-14")]
    public async Task Create_MissingFile_WritesItInANewFolder()
    {
        var file = CreateFile();
        Assert.IsInstanceOfType<SettingsMissing>(await file.ReadAsync(context.CancellationToken));

        Assert.IsInstanceOfType<StoreWritten>(await file.CreateAsync(New, context.CancellationToken));

        AssertOnlyFile(New);
    }

    [TestMethod]
    [Requirement("UI-14")]
    public async Task Create_SeveralProcessesTogether_OnlyOneWins()
    {
        var contents = Enumerable.Range(0, 8).Select(index => Encoding.UTF8.GetBytes($"content {index}")).ToList();

        var outcomes = await Task.WhenAll(contents.Select(content => CreateFile().CreateAsync(content, context.CancellationToken)));

        var winner = outcomes.Index().Single(outcome => outcome.Item is StoreWritten).Index;
        Assert.AreEqual(7, outcomes.Count(outcome => outcome is StoreOccupied));
        AssertOnlyFile(contents[winner]);
    }

    [TestMethod]
    [Requirement("UI-10")]
    public async Task Replace_ExistingFile_WritesTheNewContent()
    {
        await WriteOldAsync();

        Assert.IsInstanceOfType<StoreWritten>(await CreateFile().ReplaceAsync(New, context.CancellationToken));

        AssertOnlyFile(New);
    }

    [TestMethod]
    public async Task Replace_FileHeldByAnotherProgram_FailsAndKeepsTheOriginal()
    {
        await WriteOldAsync();
        IStoreWriteOutcome outcome;
        await using (File.Open(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            outcome = await CreateFile().ReplaceAsync(New, context.CancellationToken);

        Assert.IsInstanceOfType<StoreFailed>(outcome);
        AssertOnlyFile(Old);
    }

    [TestMethod]
    [Requirement("UI-10")]
    public async Task Replace_FileReleasedByAnotherProcessAfterAMoment_Succeeds()
    {
        await WriteOldAsync();
        // Un'altra istanza sta leggendo il file e lo chiude mentre questa attende di riprovare.
        await using var reader = File.Open(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var file = new SettingsFile(Folder, new FixedClock(reader.Dispose));

        Assert.IsInstanceOfType<StoreWritten>(await file.ReplaceAsync(New, context.CancellationToken));

        AssertOnlyFile(New);
    }

    [TestMethod]
    public async Task Replace_Interrupted_KeepsTheOriginalAndNoTemporaryFile()
    {
        await WriteOldAsync();
        using var interruption = new CancellationTokenSource();
        var filesDuringTheWrite = 0;
        // L'interruzione arriva quando il contenuto viene richiesto per scriverlo nel file temporaneo.
        using var content = new ObservedContent(() =>
        {
            filesDuringTheWrite = Directory.GetFiles(Folder).Length;
            interruption.Cancel();
        });

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateFile().ReplaceAsync(content.Memory, interruption.Token));

        Assert.AreEqual(2, filesDuringTheWrite, "The original must still exist next to the temporary file");
        AssertOnlyFile(Old);
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Read_FileHeldByAnotherProgram_ReportsTheWindowsError()
    {
        await WriteOldAsync();
        await using var holder = File.Open(FilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        Assert.AreEqual(new StoreFailed(32), await CreateFile().ReadAsync(context.CancellationToken));
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Read_FolderInPlaceOfTheFile_IsAFailure()
    {
        Directory.CreateDirectory(FilePath);

        Assert.AreEqual(new StoreFailed(5), await CreateFile().ReadAsync(context.CancellationToken));
    }

    [TestMethod]
    [Requirement("UI-11")]
    public async Task KeepCopy_TwiceInTheSameSecond_KeepsBothAndTheOriginal()
    {
        await WriteOldAsync();
        var first = (StoreCopied)await CreateFile().KeepCopyAsync(context.CancellationToken);
        await File.WriteAllBytesAsync(FilePath, New, context.CancellationToken);
        var second = (StoreCopied)await CreateFile().KeepCopyAsync(context.CancellationToken);

        Assert.AreEqual(Path.Combine(Folder, "settings.unreadable-20270102-130405.json"), first.CopyPath);
        Assert.AreEqual(Path.Combine(Folder, "settings.unreadable-20270102-130405-2.json"), second.CopyPath);
        Assert.AreSequenceEqual(Old, File.ReadAllBytes(first.CopyPath));
        Assert.AreSequenceEqual(New, File.ReadAllBytes(second.CopyPath));
        Assert.AreSequenceEqual(New, File.ReadAllBytes(FilePath));
    }

    [TestMethod]
    public async Task KeepCopy_MissingFile_SaysSo() =>
        Assert.IsInstanceOfType<SettingsMissing>(await CreateFile().KeepCopyAsync(context.CancellationToken));

    [TestMethod]
    [Requirement("UI-11")]
    public async Task Start_CorruptedFile_KeepsItAndWarns()
    {
        await WriteOldAsync();

        var home = (await StartAsync()).Home;

        var copy = Directory.GetFiles(Folder, "settings.unreadable-*.json").Single();
        Assert.AreSequenceEqual(Old, File.ReadAllBytes(copy));
        StringAssert.Contains(home.Warnings.Single().Message, copy);
        StringAssert.Contains(File.ReadAllText(FilePath), "\"recentRepositories\": 10");
    }

    public void Dispose() => sandbox.Dispose();

    private SettingsFile CreateFile() => new(Folder, new FixedClock());

    private async Task WriteOldAsync()
    {
        Directory.CreateDirectory(Folder);
        await File.WriteAllBytesAsync(FilePath, Old, context.CancellationToken);
    }

    /// <summary>Avvia l'app, senza finestre, con il profilo della prova.</summary>
    private async Task<(HomeViewModel Home, Func<SettingsViewModel> CreateSettings)> StartAsync()
    {
        var environment = sandbox.CreateEnvironment();
        environment["APPDATA"] = sandbox.Root;
        var factory = new ViewModelFactory(new ImmediateDispatcher(), environment);
        var home = factory.CreateMainWindow(new NoSettingsDialog()).Home;
        await home.StartAsync(context.CancellationToken);
        return (home, factory.CreateSettings);
    }

    private void AssertOnlyFile(byte[] content)
    {
        Assert.AreSequenceEqual([FilePath], Directory.GetFiles(Folder));
        Assert.AreSequenceEqual(content, File.ReadAllBytes(FilePath));
    }

    /// <summary>Contenuto che segnala quando viene letto.</summary>
    private sealed class ObservedContent(Action read) : MemoryManager<byte>
    {
        private readonly byte[] content = new byte[10_000];

        // Senza la lunghezza esplicita la classe base leggerebbe il contenuto già qui.
        public override Memory<byte> Memory => CreateMemory(content.Length);

        public override Span<byte> GetSpan()
        {
            read();
            return content;
        }

        public override MemoryHandle Pin(int elementIndex = 0)
        {
            read();
            return content.AsMemory(elementIndex).Pin();
        }

        public override void Unpin()
        {
        }

        protected override void Dispose(bool disposing)
        {
        }
    }

    private sealed class FixedClock(Action? whenWaiting = null) : TimeProvider
    {
        /// <summary>Le attese finiscono subito, dopo aver eseguito l'azione del test.</summary>
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            whenWaiting?.Invoke();
            return base.CreateTimer(callback, state, TimeSpan.Zero, period);
        }

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => new(2027, 1, 2, 13, 4, 5, TimeSpan.Zero);
    }
}
