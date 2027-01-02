namespace Deprecabile.GitGui.Application;

/// <summary>
/// Unico punto che applica la tabella delle opzioni forzate (doc/roadmap/03_git_startup.md).
/// </summary>
internal static class ForcedGitOptions
{
    public static IReadOnlyList<string> Apply(params IEnumerable<string> command) =>
        ["-c", "protocol.ssh.allow=never", "-c", "submodule.recurse=false", .. command];
}
