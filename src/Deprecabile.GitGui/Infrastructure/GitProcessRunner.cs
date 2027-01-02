using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Infrastructure;

internal sealed class GitProcessRunner(IReadOnlyDictionary<string, string> inheritedEnvironment) : IGitProcessRunner
{
    private readonly IReadOnlyDictionary<string, string> environment = GitEnvironment.ForReading(inheritedEnvironment);

    // L'avvio di un processo è sincrono e un antivirus può rallentarlo: non si fa mai sul thread di chi chiama.
    public Task<IGitProcessOutcome> ReadAsync(GitProcessRequest request, CancellationToken cancellation) =>
        Task.Run(() => RunAsync(request, cancellation), cancellation);

    private async Task<IGitProcessOutcome> RunAsync(GitProcessRequest request, CancellationToken cancellation)
    {
        using var job = new ProcessJob();
        using var process = new Process { StartInfo = CreateStartInfo(request) };
        try
        {
            process.Start();
        }
        catch (Win32Exception error)
        {
            return new GitProcessNotStarted(error.NativeErrorCode);
        }

        // Il processo nasce sospeso: nessun figlio può esistere prima che il job sia pronto ad accoglierlo.
        Action terminate = job.TryAdd(process) ? job.Terminate : () => process.Kill(entireProcessTree: true);
        process.SafeHandle.Resume();
        process.StandardInput.Close();
        using var output = new MemoryStream();
        string errorText;
        // Le letture terminano quando muore l'ultimo processo che scrive: dopo un annullamento non resta nulla in esecuzione.
        await using (cancellation.Register(terminate))
        {
            var readError = process.StandardError.ReadToEndAsync(CancellationToken.None);
            await Task.WhenAll(process.StandardOutput.BaseStream.CopyToAsync(output, CancellationToken.None), readError);
            await process.WaitForExitAsync(CancellationToken.None);
            errorText = await readError;
        }

        cancellation.ThrowIfCancellationRequested();
        return new GitProcessExited(process.ExitCode, output.ToArray(), errorText);
    }

    private ProcessStartInfo CreateStartInfo(GitProcessRequest request)
    {
        var start = new ProcessStartInfo(request.Executable, request.Arguments)
        {
            WorkingDirectory = request.WorkingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            StartSuspended = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardErrorEncoding = Encoding.UTF8,
        };
        start.Environment.Clear();
        foreach (var (name, value) in environment) start.Environment[name] = value;
        return start;
    }
}
