namespace Deprecabile.GitGui.Infrastructure;

/// <summary>Ambiente controllato di ogni processo git (doc/architettura.md §3.2).</summary>
internal static class GitEnvironment
{
    public static IReadOnlyDictionary<string, string> ForReading(IReadOnlyDictionary<string, string> inherited)
    {
        // Windows non distingue maiuscole e minuscole nei nomi delle variabili.
        var environment = new Dictionary<string, string>(inherited, StringComparer.OrdinalIgnoreCase)
        {
            ["GIT_TERMINAL_PROMPT"] = "0",
            ["GIT_ASKPASS"] = "",
            ["GIT_EDITOR"] = ":",
            ["GIT_SEQUENCE_EDITOR"] = ":",
            ["GIT_LITERAL_PATHSPECS"] = "1",
            ["LC_ALL"] = "C",
            ["GIT_OPTIONAL_LOCKS"] = "0",
            ["GIT_LFS_SKIP_SMUDGE"] = "1",
        };
        environment.Remove("GIT_ALLOW_PROTOCOL");
        return environment;
    }
}
