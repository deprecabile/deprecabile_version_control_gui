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
    }

    public MainWindowViewModel CreateMainWindow() => new(new GitStatusViewModel(gitCheck, dispatcher));

    public UnexpectedErrorViewModel CreateUnexpectedError(Exception error) => new(error);

    private static Dictionary<string, string> ReadEnvironment()
    {
        var environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // Un processo può ereditare due variabili che differiscono solo per le maiuscole, come PATH e Path.
        foreach (DictionaryEntry variable in Environment.GetEnvironmentVariables())
            environment.TryAdd((string)variable.Key, (string?)variable.Value ?? "");
        return environment;
    }
}
