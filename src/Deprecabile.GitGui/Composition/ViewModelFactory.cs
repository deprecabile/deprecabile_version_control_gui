using System.Collections;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Infrastructure;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.Composition;

/// <summary>Unico punto in cui si costruiscono gli oggetti della libreria.</summary>
public sealed class ViewModelFactory
{
    private readonly IUiDispatcher dispatcher;
    private readonly GitStartupCheck gitCheck;
    private readonly SettingsService settings;

    public ViewModelFactory(IUiDispatcher dispatcher)
        : this(dispatcher, ReadEnvironment())
    {
    }

    /// <param name="environment">Ambiente ereditato dal processo. I test ne passano uno proprio.</param>
    internal ViewModelFactory(IUiDispatcher dispatcher, IReadOnlyDictionary<string, string> environment)
    {
        this.dispatcher = dispatcher;
        gitCheck = new GitStartupCheck(
            new GitLocator(environment.GetValueOrDefault("PATH", ""), File.Exists),
            new GitProcessRunner(environment), TimeProvider.System);
        // Un solo componente per tutte le finestre del processo.
        settings = new SettingsService(new SettingsFile(
            Path.Combine(FindApplicationData(environment), "DeprecabileVersionControlGui"), TimeProvider.System));
    }

    /// <param name="settingsDialog">Apre i Settings davanti alla finestra a cui appartiene il ViewModel.</param>
    public MainWindowViewModel CreateMainWindow(ISettingsDialog settingsDialog) => new(new HomeViewModel(
        new GitStatusViewModel(gitCheck, dispatcher), settings, CreateSettings, settingsDialog, dispatcher));

    public SettingsViewModel CreateSettings() => new(settings, dispatcher);

    public UnexpectedErrorViewModel CreateUnexpectedError(Exception error) => new(error);

    // La variabile permette di usare un profilo diverso per un solo processo, a differenza della cartella di sistema.
    private static string FindApplicationData(IReadOnlyDictionary<string, string> environment) =>
        environment.GetValueOrDefault("APPDATA", "") is var folder && Path.IsPathFullyQualified(folder)
            ? folder : Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    private static Dictionary<string, string> ReadEnvironment()
    {
        var environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // Un processo può ereditare due variabili che differiscono solo per le maiuscole, come PATH e Path.
        foreach (DictionaryEntry variable in Environment.GetEnvironmentVariables())
            environment.TryAdd((string)variable.Key, (string?)variable.Value ?? "");
        return environment;
    }
}
