using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Presentation;

/// <summary>Dice se git è utilizzabile e, quando non lo è, che cosa deve fare l'utente.</summary>
public sealed class GitStatusViewModel : ObservableObject
{
    private readonly GitStartupCheck check;
    private readonly IUiDispatcher dispatcher;

    internal GitStatusViewModel(GitStartupCheck check, IUiDispatcher dispatcher)
    {
        this.check = check;
        this.dispatcher = dispatcher;
    }

    /// <summary>Vero solo dopo un controllo riuscito: fino ad allora nessuna funzione può usare git.</summary>
    public bool IsReady { get; private set => Set(ref field, value); }

    public bool HasProblem { get; private set => Set(ref field, value); }

    public string Summary { get; private set => Set(ref field, value); } = "Checking Git…";

    /// <summary>Spiegazione del problema, vuota se non c'è.</summary>
    public string Details { get; private set => Set(ref field, value); } = "";

    public async Task CheckAsync(CancellationToken cancellation)
    {
        var availability = await check.RunAsync(cancellation);
        await dispatcher.InvokeAsync(() => Show(availability));
    }

    private void Show(IGitAvailability availability)
    {
        const string install = $"Install Git {GitVersion.MinimumText} or later";
        const string repair = $"Repair or reinstall Git {GitVersion.MinimumText} or later, then restart the application.";

        (Summary, Details) = availability switch
        {
            GitReady git => ($"Git {git.Version.Text}", ""),
            GitNotFound => ("Git was not found",
                $"No folder in the PATH contains git.exe. {install}, make sure its folder is in the PATH, then restart the application."),
            GitNotRunnable git => ("Git could not be started",
                $"Windows could not run {git.Executable} (error {git.ErrorCode}). {repair}"),
            GitNotRecognized git => ("Git did not report its version",
                $"{git.Executable} --version ended with code {git.ExitCode} and answered"
                + (git.Response == "" ? " nothing." : $": {git.Response}") + $"\n{repair}"),
            GitNotResponding git => ("Git is not responding",
                $"{git.Executable} did not answer in time. {repair}"),
            GitTooOld git => ("Git is too old",
                $"{git.Executable} is version {git.Version.Text}. {install}, then restart the application."),
            _ => throw new InvalidOperationException($"Unknown availability: {availability}"),
        };
        IsReady = availability is GitReady;
        HasProblem = !IsReady;
    }
}
