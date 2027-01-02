using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Infrastructure;

/// <summary>Cerca <c>git.exe</c> nelle sole directory assolute del PATH ricevuto.</summary>
internal sealed class GitLocator(string searchPath, Func<string, bool> fileExists) : IGitLocator
{
    // Una voce del PATH può stare su un disco di rete lento: la ricerca non si fa mai sul thread di chi chiama.
    public Task<string?> FindAsync(CancellationToken cancellation) => Task.Run(() => Find(cancellation), cancellation);

    private string? Find(CancellationToken cancellation)
    {
        foreach (var entry in searchPath.Split(';'))
        {
            cancellation.ThrowIfCancellationRequested();
            var directory = entry.Trim().Trim('"');
            // Una voce relativa dipende dalla cartella corrente, che può essere un repository non fidato.
            if (!Path.IsPathFullyQualified(directory)) continue;
            var candidate = Path.Combine(directory, "git.exe");
            if (fileExists(candidate)) return candidate;
        }

        return null;
    }
}
