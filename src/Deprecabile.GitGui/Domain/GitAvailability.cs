namespace Deprecabile.GitGui.Domain;

/// <summary>Esito della ricerca di git all'avvio.</summary>
internal interface IGitAvailability;

internal sealed record GitReady(string Executable, GitVersion Version) : IGitAvailability;

internal sealed record GitNotFound : IGitAvailability;

internal sealed record GitNotRunnable(string Executable, int ErrorCode) : IGitAvailability;

/// <param name="Response">Ciò che il programma ha risposto al posto della versione. Può essere vuoto.</param>
internal sealed record GitNotRecognized(string Executable, int ExitCode, string Response) : IGitAvailability;

/// <summary>Il programma si è avviato ma non ha risposto in tempo.</summary>
internal sealed record GitNotResponding(string Executable) : IGitAvailability;

internal sealed record GitTooOld(string Executable, GitVersion Version) : IGitAvailability;
