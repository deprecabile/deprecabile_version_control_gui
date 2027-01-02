using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Application;

/// <summary>Proprietario delle preferenze, condiviso da tutte le finestre del processo.</summary>
internal sealed class SettingsService(ISettingsStore store)
{
    // Letture e salvataggi di finestre diverse si eseguono uno alla volta.
    private readonly SemaphoreSlim gate = new(1, 1);
    private bool isLoaded;
    private bool mustKeepACopy;

    public string Location => store.Location;

    public UserSettings Current { get; private set; } = UserSettings.Default;

    /// <summary>
    /// Legge le preferenze alla prima chiamata e restituisce i problemi trovati. Le chiamate successive non
    /// rileggono il file, perché le modifiche fatte a mano valgono dall'avvio seguente (UI-14).
    /// </summary>
    public async Task<IReadOnlyList<ISettingsNotice>> LoadAsync(CancellationToken cancellation)
    {
        await gate.WaitAsync(cancellation);
        try
        {
            if (isLoaded) return [];
            var notices = await ReadOrCreateAsync(cancellation);
            isLoaded = true;
            return notices;
        }
        finally
        {
            gate.Release();
        }
    }

    /// <summary>Scrive le preferenze e, solo se riesce, le rende correnti. Restituisce il codice di errore, o <c>null</c>.</summary>
    public async Task<int?> SaveAsync(UserSettings settings, CancellationToken cancellation)
    {
        await gate.WaitAsync(cancellation);
        try
        {
            // L'utente non ha mai visto i valori di un file che non si è potuto leggere: non si perdono.
            if (mustKeepACopy && await store.SetAsideAsync(cancellation) is StoreFailed copyFailure) return copyFailure.ErrorCode;
            mustKeepACopy = false;

            if (await store.ReplaceAsync(SettingsDocument.Write(settings), cancellation) is StoreFailed failure) return failure.ErrorCode;
            Current = settings;
            return null;
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<IReadOnlyList<ISettingsNotice>> ReadOrCreateAsync(CancellationToken cancellation)
    {
        var stored = await store.ReadAsync(cancellation);
        if (stored is SettingsMissing)
        {
            var created = await CreateDefaultAsync(cancellation);
            if (created is not StoreOccupied) return Describe(created);
            stored = await store.ReadAsync(cancellation);
        }

        return stored switch
        {
            SettingsFound file when SettingsDocument.Read(file.Content) is { } reading => Accept(reading),
            SettingsFound => await ReplaceUnreadableAsync(cancellation),
            StoreFailed failure => LeaveUntouched(failure),
            // Il file è scomparso di nuovo: lo ricreerà il prossimo salvataggio.
            SettingsMissing => [],
            _ => throw new InvalidOperationException($"Unknown content: {stored}"),
        };
    }

    private IReadOnlyList<ISettingsNotice> Accept(SettingsReading reading)
    {
        Current = reading.Settings;
        return reading.Replaced;
    }

    private async Task<IReadOnlyList<ISettingsNotice>> ReplaceUnreadableAsync(CancellationToken cancellation) =>
        await store.SetAsideAsync(cancellation) switch
        {
            StoreSetAside copy => [new SettingsUnreadable(copy.CopyPath), .. Describe(await CreateDefaultAsync(cancellation))],
            StoreFailed failure => LeaveUntouched(failure),
            _ => [],
        };

    private IReadOnlyList<ISettingsNotice> LeaveUntouched(StoreFailed failure)
    {
        mustKeepACopy = true;
        return [new SettingsUntouched(failure.ErrorCode)];
    }

    private Task<IStoreWriteOutcome> CreateDefaultAsync(CancellationToken cancellation) =>
        store.CreateAsync(SettingsDocument.Write(UserSettings.Default), cancellation);

    private static IReadOnlyList<ISettingsNotice> Describe(IStoreWriteOutcome created) =>
        created is StoreFailed failure ? [new SettingsNotCreated(failure.ErrorCode)] : [];
}
