using System.Text;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests.Fakes;

/// <summary><c>settings.json</c> in memoria, con gli errori decisi dal test.</summary>
internal sealed class FakeSettingsStore(string? content = null) : ISettingsStore
{
    public const string CopyPath = @"C:\profile\settings.unreadable.json";

    private int pendingWrites;

    public string Location => @"C:\profile\settings.json";

    /// <summary>Contenuto del file, <c>null</c> se non esiste.</summary>
    public string? Content { get; private set; } = content;

    public string? Copy { get; private set; }

    public int Reads { get; private set; }

    public int Writes { get; private set; }

    public int? ReadError { get; set; }

    public int? WriteError { get; set; }

    public int? CopyError { get; set; }

    /// <summary>Contenuto che un altro processo scrive un attimo prima della creazione.</summary>
    public string? CreatedByAnotherProcess { get; set; }

    /// <summary>Se impostato, le scritture attendono che il test lo completi.</summary>
    public TaskCompletionSource? WriteGate { get; set; }

    public Task<IStoredSettings> ReadAsync(CancellationToken cancellation)
    {
        Reads++;
        return Task.FromResult<IStoredSettings>(
            ReadError is { } code ? new StoreFailed(code)
            : Content is null ? new SettingsMissing()
            : new SettingsFound(Encoding.UTF8.GetBytes(Content)));
    }

    public Task<IStoreWriteOutcome> CreateAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation)
    {
        Content ??= CreatedByAnotherProcess;
        return Content is null ? WriteAsync(content) : Task.FromResult<IStoreWriteOutcome>(new StoreOccupied());
    }

    public Task<IStoreWriteOutcome> ReplaceAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation) => WriteAsync(content);

    public Task<IStoreCopyOutcome> KeepCopyAsync(CancellationToken cancellation)
    {
        if (CopyError is { } code) return Task.FromResult<IStoreCopyOutcome>(new StoreFailed(code));
        if (Content is null) return Task.FromResult<IStoreCopyOutcome>(new SettingsMissing());
        Copy = Content;
        return Task.FromResult<IStoreCopyOutcome>(new StoreCopied(CopyPath));
    }

    private async Task<IStoreWriteOutcome> WriteAsync(ReadOnlyMemory<byte> content)
    {
        if (++pendingWrites > 1) throw new InvalidOperationException("Two writes at the same time.");
        if (WriteGate is not null) await WriteGate.Task;
        pendingWrites--;
        if (WriteError is { } code) return new StoreFailed(code);
        Writes++;
        Content = Encoding.UTF8.GetString(content.Span);
        return new StoreWritten();
    }
}
