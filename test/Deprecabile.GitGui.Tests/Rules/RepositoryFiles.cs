namespace Deprecabile.GitGui.Tests.Rules;

/// <summary>Legge specifiche e sorgenti del checkout in cui la suite è stata compilata.</summary>
internal static class RepositoryFiles
{
    public const string Library = "src/Deprecabile.GitGui";
    public const string App = "src/Deprecabile.GitGui.App";

    private static readonly string Root = FindRoot();

    public static string Read(string path) => File.ReadAllText(Path.Combine(Root, path));

    public static bool Exists(string path) => File.Exists(Path.Combine(Root, path));

    /// <summary>File con l'estensione indicata, esclusi i prodotti della compilazione. Un elenco vuoto è un errore.</summary>
    public static IReadOnlyList<SourceFile> ReadAll(string directory, string extension)
    {
        var files = Directory.EnumerateFiles(Path.Combine(Root, directory), $"*{extension}", SearchOption.AllDirectories)
            .Select(file => (File: file, Path: Path.GetRelativePath(Root, file).Replace('\\', '/')))
            .Where(file => !file.Path.Split('/').Any(part => part is "bin" or "obj"))
            .Select(file => new SourceFile(file.Path, File.ReadAllText(file.File)))
            .ToList();
        return files.Count > 0 ? files : throw new InvalidOperationException($"No {extension} files in {directory}.");
    }

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "Deprecabile.GitGui.slnx"))) return directory.FullName;
        throw new InvalidOperationException("The test suite must run inside the repository checkout.");
    }
}
