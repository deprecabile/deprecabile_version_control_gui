using System.Globalization;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Infrastructure;

/// <summary><c>settings.json</c> nella cartella indicata, creata quando serve.</summary>
internal sealed class SettingsFile(string directory, TimeProvider clock) : ISettingsStore
{
    private const int AccessDenied = 5;
    private const int SharingViolation = 32;
    private const int LockViolation = 33;
    private const int MoveAttempts = 10;
    private static readonly TimeSpan MoveRetryDelay = TimeSpan.FromMilliseconds(50);

    public string Location { get; } = Path.Combine(directory, "settings.json");

    // Aprire, rinominare ed eliminare un file sono operazioni sincrone: non si fanno mai sul thread di chi chiama.
    public Task<IStoredSettings> ReadAsync(CancellationToken cancellation) => Task.Run<IStoredSettings>(async () =>
    {
        try
        {
            // La condivisione completa evita di intralciare un'altra istanza che scrive.
            await using var file = new FileStream(Location, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete, bufferSize: 4096, FileOptions.Asynchronous);
            using var content = new MemoryStream();
            await file.CopyToAsync(content, cancellation);
            return new SettingsFound(content.ToArray());
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return new SettingsMissing();
        }
        catch (Exception error) when (IsFileError(error))
        {
            return Failure(error);
        }
    }, cancellation);

    public Task<IStoreWriteOutcome> CreateAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation) =>
        Task.Run<IStoreWriteOutcome>(async () =>
        {
            try
            {
                await WriteAsync(content, overwrite: false, cancellation);
                return new StoreWritten();
            }
            catch (Exception error) when (IsFileError(error))
            {
                return File.Exists(Location) ? new StoreOccupied() : Failure(error);
            }
        }, cancellation);

    public Task<IStoreWriteOutcome> ReplaceAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation) =>
        Task.Run<IStoreWriteOutcome>(async () =>
        {
            try
            {
                await WriteAsync(content, overwrite: true, cancellation);
                return new StoreWritten();
            }
            catch (Exception error) when (IsFileError(error))
            {
                return Failure(error);
            }
        }, cancellation);

    public Task<IStoreCopyOutcome> KeepCopyAsync(CancellationToken cancellation) => Task.Run<IStoreCopyOutcome>(() =>
    {
        var name = "settings.unreadable-" + clock.GetLocalNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        for (var attempt = 1; ; attempt++)
        {
            cancellation.ThrowIfCancellationRequested();
            var copy = Path.Combine(directory, attempt == 1 ? $"{name}.json" : $"{name}-{attempt}.json");
            // Il nome può appartenere a una copia dello stesso secondo: si passa al successivo.
            if (Path.Exists(copy)) continue;
            try
            {
                File.Copy(Location, copy);
                return new StoreCopied(copy);
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return new SettingsMissing();
            }
            catch (Exception error) when (IsFileError(error))
            {
                return Failure(error);
            }
        }
    }, cancellation);

    private async Task WriteAsync(ReadOnlyMemory<byte> content, bool overwrite, CancellationToken cancellation)
    {
        Directory.CreateDirectory(directory);
        // Sta nella stessa cartella, perché solo sullo stesso volume la sostituzione è un'unica operazione.
        var temporary = $"{Location}.{Guid.NewGuid():N}.tmp";
        try
        {
            await using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, bufferSize: 4096, FileOptions.Asynchronous))
            {
                await file.WriteAsync(content, cancellation);
                // Il contenuto deve essere sul disco prima di prendere il posto dell'originale.
                file.Flush(flushToDisk: true);
            }

            await MoveAsync(temporary, overwrite, cancellation);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    // Windows non sostituisce un file che un'altra istanza o un antivirus tengono aperto anche solo per un istante.
    private async Task MoveAsync(string temporary, bool overwrite, CancellationToken cancellation)
    {
        for (var attempt = 1; ; attempt++)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                File.Move(temporary, Location, overwrite);
                return;
            }
            catch (Exception error) when (overwrite && attempt < MoveAttempts && IsInUse(error))
            {
                await Task.Delay(MoveRetryDelay, clock, cancellation);
            }
        }
    }

    private static bool IsInUse(Exception error) =>
        IsFileError(error) && Failure(error).ErrorCode is (AccessDenied or SharingViolation or LockViolation);

    private static bool IsFileError(Exception error) => error is IOException or UnauthorizedAccessException;

    // Gli ultimi 16 bit di HResult sono il codice di errore di Windows.
    private static StoreFailed Failure(Exception error) => new(error.HResult & 0xFFFF);
}
