using System.Globalization;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Presentation;

/// <summary>Modifica delle preferenze. Nulla cambia finché l'utente non salva.</summary>
public sealed class SettingsViewModel : ObservableObject
{
    private readonly SettingsService service;
    private readonly IUiDispatcher dispatcher;

    internal SettingsViewModel(SettingsService service, IUiDispatcher dispatcher)
    {
        this.service = service;
        this.dispatcher = dispatcher;
        SaveCommand = new AsyncCommand(SaveAsync, () => Parse() is not null);
        var current = service.Current;
        InitialFolder = UserSettings.FormatFolder(current.InitialFolder);
        RecentRepositories = current.RecentRepositories.ToString(CultureInfo.InvariantCulture);
        LargeFileThreshold = current.LargeFileThresholdMB.ToString(CultureInfo.InvariantCulture);
        WordWrap = current.WordWrap;
    }

    /// <summary>Le preferenze sono state salvate e la finestra si può chiudere.</summary>
    public event EventHandler? Saved;

    public string Title => "Settings";

    public string InitialFolder
    {
        get;
        set
        {
            Set(ref field, value);
            InitialFolderError = UserSettings.ParseFolder(value) is null ? "Enter the full path of a folder, such as C:/dev." : "";
            SaveCommand.Refresh();
        }
    } = "";

    public string RecentRepositories
    {
        get;
        set
        {
            Set(ref field, value);
            RecentRepositoriesError = Explain(value, UserSettings.RecentRepositoriesRange);
            SaveCommand.Refresh();
        }
    } = "";

    public string LargeFileThreshold
    {
        get;
        set
        {
            Set(ref field, value);
            LargeFileThresholdError = Explain(value, UserSettings.LargeFileThresholdRange);
            SaveCommand.Refresh();
        }
    } = "";

    public bool WordWrap { get; set => Set(ref field, value); }

    /// <summary>Motivo per cui il valore non è accettato, vuoto se è valido.</summary>
    public string InitialFolderError { get; private set => Set(ref field, value); } = "";

    public string RecentRepositoriesError { get; private set => Set(ref field, value); } = "";

    public string LargeFileThresholdError { get; private set => Set(ref field, value); } = "";

    /// <summary>Motivo per cui l'ultimo salvataggio non è riuscito, vuoto se non c'è.</summary>
    public string SaveError { get; private set => Set(ref field, value); } = "";

    public AsyncCommand SaveCommand { get; }

    /// <summary>Copia del file precedente, se il salvataggio ne ha sostituito uno mai letto.</summary>
    internal string? KeptCopyPath { get; private set; }

    private async Task SaveAsync()
    {
        // Un salvataggio dura un istante e non si annulla: chiudere la finestra non deve lasciarlo a metà.
        var outcome = await service.SaveAsync(Parse()!, CancellationToken.None);
        await dispatcher.InvokeAsync(() => Show(outcome));
    }

    private void Show(ISettingsSaveOutcome outcome)
    {
        switch (outcome)
        {
            case SettingsSaved saved:
                SaveError = "";
                KeptCopyPath = saved.CopyPath;
                Saved?.Invoke(this, EventArgs.Empty);
                break;
            case SettingsNotSaved failure:
                SaveError = $"The settings could not be saved to {service.Location} (Windows error {failure.ErrorCode}).";
                break;
            default:
                throw new InvalidOperationException($"Unknown outcome: {outcome}");
        }
    }

    private UserSettings? Parse() =>
        UserSettings.ParseFolder(InitialFolder) is { } folder
        && ParseInteger(RecentRepositories, UserSettings.RecentRepositoriesRange) is { } recent
        && ParseInteger(LargeFileThreshold, UserSettings.LargeFileThresholdRange) is { } threshold
            ? new UserSettings(folder, recent, threshold, WordWrap) : null;

    private static string Explain(string text, IntegerRange range) =>
        ParseInteger(text, range) is null ? $"Enter a whole number from {range.Minimum} to {range.Maximum}." : "";

    private static int? ParseInteger(string text, IntegerRange range) =>
        int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var value) && range.Contains(value)
            ? value : null;
}
