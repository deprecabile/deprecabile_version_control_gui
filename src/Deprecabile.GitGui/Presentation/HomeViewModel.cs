using System.Collections.ObjectModel;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Presentation;

/// <summary>Schermata iniziale (HOME-01).</summary>
public sealed class HomeViewModel
{
    private readonly SettingsService settings;
    private readonly Func<SettingsViewModel> createSettings;
    private readonly ISettingsDialog dialog;
    private readonly IUiDispatcher dispatcher;
    private readonly ObservableCollection<WarningViewModel> warnings = [];
    private WarningViewModel? untouchedFile;
    private bool areSettingsLoaded;

    internal HomeViewModel(GitStatusViewModel git, SettingsService settings, Func<SettingsViewModel> createSettings,
        ISettingsDialog dialog, IUiDispatcher dispatcher)
    {
        this.settings = settings;
        this.createSettings = createSettings;
        this.dialog = dialog;
        this.dispatcher = dispatcher;
        Git = git;
        Warnings = new ReadOnlyObservableCollection<WarningViewModel>(warnings);
        OpenSettingsCommand = new Command(OpenSettings, () => areSettingsLoaded);
    }

    public GitStatusViewModel Git { get; }

    public ReadOnlyObservableCollection<WarningViewModel> Warnings { get; }

    /// <summary>Disponibile dopo la lettura delle preferenze: prima mostrerebbe valori non ancora letti.</summary>
    public Command OpenSettingsCommand { get; }

    /// <summary>Legge le preferenze e controlla git, in parallelo.</summary>
    public Task StartAsync(CancellationToken cancellation) =>
        Task.WhenAll(LoadSettingsAsync(cancellation), Git.CheckAsync(cancellation));

    private async Task LoadSettingsAsync(CancellationToken cancellation)
    {
        var notices = await settings.LoadAsync(cancellation);
        await dispatcher.InvokeAsync(() =>
        {
            foreach (var notice in notices)
            {
                var warning = Warn(Explain(notice));
                if (notice is SettingsUntouched) untouchedFile = warning;
            }

            areSettingsLoaded = true;
            OpenSettingsCommand.Refresh();
        });
    }

    private void OpenSettings()
    {
        var edited = createSettings();
        edited.Saved += (_, _) =>
        {
            if (edited.KeptCopyPath is not { } copy) return;
            // L'avviso dell'avvio diceva che il file non era stato modificato: ora non è più vero.
            if (untouchedFile is not null) warnings.Remove(untouchedFile);
            Warn($"{settings.Location} was replaced with the saved settings. The previous file was kept as {copy}.");
        };
        dialog.Show(edited);
    }

    private WarningViewModel Warn(string message)
    {
        var warning = new WarningViewModel(message, dismissed => warnings.Remove(dismissed));
        warnings.Add(warning);
        return warning;
    }

    private string Explain(ISettingsNotice notice) => notice switch
    {
        SettingReplaced value =>
            $"The value of \"{value.Key}\" in {settings.Location} is not valid. The default, {value.DefaultText}, is used instead.",
        SettingsUnreadable file =>
            $"{settings.Location} could not be understood, so the default settings are used. The original file was kept as {file.CopyPath}.",
        SettingsUntouched file =>
            $"{settings.Location} could not be read (Windows error {file.ErrorCode}), so the default settings are used. The file was not changed.",
        SettingsNotWritten file =>
            $"{settings.Location} could not be written (Windows error {file.ErrorCode}). The default settings are used.",
        _ => throw new InvalidOperationException($"Unknown notice: {notice}"),
    };
}
