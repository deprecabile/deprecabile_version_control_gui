namespace Deprecabile.GitGui.Domain;

/// <summary>
/// Conserva il contenuto di <c>settings.json</c>, senza interpretarlo. I codici di errore sono quelli di Windows:
/// i messaggi di sistema dipendono dalla lingua e non si mostrano.
/// </summary>
internal interface ISettingsStore
{
    /// <summary>Percorso del file, da mostrare all'utente.</summary>
    string Location { get; }

    Task<IStoredSettings> ReadAsync(CancellationToken cancellation);

    /// <summary>Crea il file se non esiste. Non sovrascrive quello creato nel frattempo da un altro processo.</summary>
    Task<IStoreWriteOutcome> CreateAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation);

    /// <summary>Sostituisce il file per intero: un'interruzione lascia intatto quello precedente.</summary>
    Task<IStoreWriteOutcome> ReplaceAsync(ReadOnlyMemory<byte> content, CancellationToken cancellation);

    /// <summary>Rinomina il file in una copia da conservare.</summary>
    Task<IStoreSetAsideOutcome> SetAsideAsync(CancellationToken cancellation);
}

internal interface IStoredSettings;

internal sealed record SettingsFound(ReadOnlyMemory<byte> Content) : IStoredSettings;

internal sealed record SettingsMissing : IStoredSettings, IStoreSetAsideOutcome;

internal interface IStoreWriteOutcome;

internal sealed record StoreWritten : IStoreWriteOutcome;

/// <summary>Un altro processo ha creato il file per primo.</summary>
internal sealed record StoreOccupied : IStoreWriteOutcome;

internal interface IStoreSetAsideOutcome;

internal sealed record StoreSetAside(string CopyPath) : IStoreSetAsideOutcome;

internal sealed record StoreFailed(int ErrorCode) : IStoredSettings, IStoreWriteOutcome, IStoreSetAsideOutcome;
