using System.Diagnostics;
using System.Text;

namespace Deprecabile.GitGui.GitTests;

/// <summary>
/// Cartella temporanea in cui eseguire il git trovato nel PATH, senza influenza della configurazione personale
/// (doc/metodologia_tdd.md §3.2). Il nome contiene uno spazio e un accento, perché ogni comando deve reggerli.
/// </summary>
internal sealed class GitSandbox : IDisposable
{
    private readonly string configuration;
    private readonly CancellationToken cancellation;

    public GitSandbox(CancellationToken cancellation)
    {
        this.cancellation = cancellation;
        Root = Directory.CreateTempSubdirectory("gitgui è ").FullName;
        configuration = Path.Combine(Root, "gitconfig");
        File.WriteAllText(configuration, """
            [user]
                name = Test Author
                email = author@example.invalid
            [init]
                defaultBranch = main
            [core]
                autocrlf = false
            """);
    }

    public static string GitPath { get; } = FindInPath("git.exe");

    public string Root { get; }

    public static string FindInPath(string executable) =>
        (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator)
        .Select(directory => directory.Trim('"')).Where(Path.IsPathFullyQualified)
        .Select(directory => Path.Combine(directory, executable)).FirstOrDefault(File.Exists)
        ?? throw new InvalidOperationException($"{executable} is required by this suite but it is not in the PATH.");

    /// <summary>
    /// Ambiente di questo processo senza la configurazione personale di git. È anche quello da far ereditare
    /// al codice di produzione, che aggiunge da sé le proprie variabili.
    /// </summary>
    public Dictionary<string, string> CreateEnvironment()
    {
        var environment = new ProcessStartInfo().Environment
            .Where(variable => !variable.Key.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(variable => variable.Key, variable => variable.Value ?? "", StringComparer.OrdinalIgnoreCase);
        environment["GIT_CONFIG_NOSYSTEM"] = "1";
        environment["GIT_CONFIG_GLOBAL"] = configuration;
        environment["GIT_AUTHOR_DATE"] = environment["GIT_COMMITTER_DATE"] = "2026-01-02T03:04:05+00:00";
        return environment;
    }

    /// <summary>Aggiunge valori alla configurazione globale della prova.</summary>
    public Task ConfigureAsync(string key, string value) =>
        GitAsync(Root, "config", "--file", configuration, key, value);

    /// <summary>Esegue git e restituisce l'esito, anche se è un fallimento.</summary>
    public Task<ProcessResult> TryGitAsync(string directory, params string[] arguments) =>
        RunAsync(GitPath, directory, arguments);

    /// <summary>Esegue un comando git di preparazione, che deve riuscire.</summary>
    public async Task<string> GitAsync(string directory, params string[] arguments)
    {
        var result = await TryGitAsync(directory, arguments);
        return result.ExitCode == 0 ? result.Output : throw new InvalidOperationException(
            $"git {string.Join(' ', arguments)} failed with code {result.ExitCode}: {result.Error}");
    }

    public async Task<ProcessResult> RunAsync(string executable, string directory, params string[] arguments)
    {
        var start = new ProcessStartInfo(executable, arguments)
        {
            WorkingDirectory = directory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        start.Environment.Clear();
        foreach (var (name, value) in CreateEnvironment()) start.Environment[name] = value;
        start.Environment["GIT_TERMINAL_PROMPT"] = "0";
        start.Environment["GIT_EDITOR"] = start.Environment["GIT_SEQUENCE_EDITOR"] = ":";
        start.Environment["LC_ALL"] = "C";

        using var process = Process.Start(start)!;
        process.StandardInput.Close();
        try
        {
            var output = process.StandardOutput.ReadToEndAsync(cancellation);
            var error = process.StandardError.ReadToEndAsync(cancellation);
            await process.WaitForExitAsync(cancellation);
            return new ProcessResult(process.ExitCode, await output, await error);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }

    public void Dispose()
    {
        // Git marca i propri oggetti come di sola lettura, e Windows rifiuta di eliminarli.
        foreach (var file in new DirectoryInfo(Root).EnumerateFiles("*", SearchOption.AllDirectories))
            file.Attributes = FileAttributes.Normal;
        Directory.Delete(Root, recursive: true);
    }
}
