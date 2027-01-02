namespace Deprecabile.GitGui.Domain;

internal interface IGitLocator
{
    /// <summary>Restituisce il percorso assoluto di git, oppure <c>null</c> se non si trova.</summary>
    Task<string?> FindAsync(CancellationToken cancellation);
}
