using System.Globalization;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Infrastructure;

/// <summary><c>settings.json</c> nella cartella indicata, creata quando serve.</summary>
internal sealed class SettingsFile(string directory, TimeProvider clock) : ISettingsStore
{
    public string Location { get; } = Path.Combine(directory, "settings.json");

    // Aprire, rinominare ed eliminare un file sono operazioni sincrone: non si fanno mai sul thread di chi chiama.
    public Task<IStoredSettings> ReadAsync(CancellationToken cancellation) => Task.Run<IStoredSettings>(async () =>
    {
        try
        {
            // La condivisione completa permette a un altro processo di salvare durante la lettura.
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

    public Task<IStoreSetAsideOutcome> SetAsideAsync(CancellationToken cancellation) => Task.Run<IStoreSetAsideOutcome>(() =>
    {
        var name = "settings.unreadable-" + clock.GetLocalNow().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        for (var attempt = 1; ; attempt++)
        {
            cancellation.ThrowIfCancellationRequested();
            var copy = Path.Combine(directory, attempt == 1 ? $"{name}.json" : $"{name}-{attempt}.json");
            try
            {
                File.Move(Location, copy);
                return new StoreSetAside(copy);
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return new SettingsMissing();
            }
            catch (Exception error) when (IsFileError(error))
            {
                // Il nome può appartenere a una copia dello stesso secondo: si passa al successivo.
                if (!Path.Exists(copy)) return Failure(error);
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

            cancellation.ThrowIfCancellationRequested();
            File.Move(temporary, Location, overwrite);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static bool IsFileError(Exception error) => error is IOException or UnauthorizedAccessException;

    // Gli ultimi 16 bit di HResult sono il codice di errore di Windows.
    private static StoreFailed Failure(Exception error) => new(error.HResult & 0xFFFF);
}
