using System.Text;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Application;

/// <summary>Stabilisce se sul sistema c'è un git utilizzabile.</summary>
internal sealed class GitStartupCheck(IGitLocator locator, IGitProcessRunner runner, TimeProvider clock)
{
    private const int MaximumResponseLength = 200;

    // Ampio, perché al primo avvio un antivirus può esaminare a lungo il programma.
    private static readonly TimeSpan AnswerTimeout = TimeSpan.FromSeconds(30);

    public async Task<IGitAvailability> RunAsync(CancellationToken cancellation)
    {
        if (await locator.FindAsync(cancellation) is not { } executable) return new GitNotFound();

        // La cartella corrente potrebbe essere un repository non fidato: si parte da una di sistema.
        var request = new GitProcessRequest(executable, ForcedGitOptions.Apply("--version"), Environment.SystemDirectory);
        using var timeout = new CancellationTokenSource(AnswerTimeout, clock);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellation, timeout.Token);
        IGitProcessOutcome outcome;
        try
        {
            outcome = await runner.ReadAsync(request, either.Token);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellation.IsCancellationRequested)
        {
            return new GitNotResponding(executable);
        }

        cancellation.ThrowIfCancellationRequested();
        return outcome switch
        {
            GitProcessNotStarted failure => new GitNotRunnable(executable, failure.ErrorCode),
            GitProcessExited exit => Interpret(executable, exit),
            _ => throw new InvalidOperationException($"Unknown outcome: {outcome}"),
        };
    }

    private static IGitAvailability Interpret(string executable, GitProcessExited exit)
    {
        var output = Encoding.UTF8.GetString(exit.Output.Span);
        if (exit.ExitCode != 0 || GitVersionParser.Parse(output) is not { } version)
            return new GitNotRecognized(executable, exit.ExitCode, FirstLine(exit.Error + "\n" + output));
        return version.IsSupported ? new GitReady(executable, version) : new GitTooOld(executable, version);
    }

    private static string FirstLine(string text)
    {
        var line = text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).FirstOrDefault("");
        return line.Length <= MaximumResponseLength ? line : line[..MaximumResponseLength] + "…";
    }
}
