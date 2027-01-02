namespace Deprecabile.GitGui.Domain;

/// <summary>Preferenze dell'utente, sempre valide (UI-22).</summary>
/// <param name="InitialFolder">Percorso assoluto con i separatori di Windows. Può non esistere più.</param>
internal sealed record UserSettings(string InitialFolder, int RecentRepositories, int LargeFileThresholdMB, bool WordWrap)
{
    private static readonly char[] InvalidCharacters = [.. Path.GetInvalidPathChars(), '<', '>', '"', '*', '?'];

    public static UserSettings Default { get; } = new(@"C:\", 10, 5, false);

    public static IntegerRange RecentRepositoriesRange { get; } = new(1, 50);

    public static IntegerRange LargeFileThresholdRange { get; } = new(1, 100);

    /// <summary>
    /// Interpreta un percorso scritto dall'utente con <c>/</c> o <c>\</c>. È <c>null</c> se non è una cartella assoluta.
    /// </summary>
    public static string? ParseFolder(string text)
    {
        var folder = text.Trim().Replace('/', '\\');
        // Dopo la lettera dell'unità un altro ':' indicherebbe un flusso alternativo di NTFS, non una cartella.
        var valid = Path.IsPathFullyQualified(folder) && folder.LastIndexOf(':') <= 1
            && folder.IndexOfAny(InvalidCharacters) < 0;
        return valid ? folder : null;
    }

    /// <summary>Scrive un percorso con <c>/</c>, che in JSON non va raddoppiato.</summary>
    public static string FormatFolder(string folder) => folder.Replace('\\', '/');
}

/// <summary>Intervallo con estremi inclusi.</summary>
internal sealed record IntegerRange(int Minimum, int Maximum)
{
    public bool Contains(int value) => value >= Minimum && value <= Maximum;
}
