namespace Deprecabile.GitGui.Domain;

/// <summary>Esegue un comando git. Un comando fallito è un esito, non un'eccezione.</summary>
internal interface IGitProcessRunner
{
    /// <summary>
    /// Esegue un comando che non modifica il repository. L'annullamento termina il processo e i suoi figli.
    /// </summary>
    Task<IGitProcessOutcome> ReadAsync(GitProcessRequest request, CancellationToken cancellation);
}

/// <param name="Executable">Percorso assoluto di git: un nome semplice verrebbe cercato anche nella cartella corrente.</param>
internal sealed record GitProcessRequest(string Executable, IReadOnlyList<string> Arguments, string WorkingDirectory);

internal interface IGitProcessOutcome;

/// <param name="Output">Byte originali: il contenuto dei file può avere qualunque codifica.</param>
internal sealed record GitProcessExited(int ExitCode, ReadOnlyMemory<byte> Output, string Error) : IGitProcessOutcome;

/// <param name="ErrorCode">Codice di Windows. Il messaggio di sistema dipende dalla lingua e non si mostra.</param>
internal sealed record GitProcessNotStarted(int ErrorCode) : IGitProcessOutcome;
