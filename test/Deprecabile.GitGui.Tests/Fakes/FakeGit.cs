using System.Text;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests.Fakes;

/// <summary>Sistema con un git che risponde come deciso dal test.</summary>
internal sealed class FakeGit(string? path, IGitProcessOutcome? outcome = null) : IGitLocator, IGitProcessRunner
{
    public const string Path = @"C:\Program Files\Git\cmd\git.exe";

    private bool hangs;

    public List<GitProcessRequest> Requests { get; } = [];

    public static FakeGit Answering(string output) => new(Path, Exited(0, output));

    public static GitProcessExited Exited(int code, string output, string error = "") =>
        new(code, Encoding.UTF8.GetBytes(output), error);

    public Task<string?> FindAsync(CancellationToken cancellation) => Task.FromResult(path);

    /// <summary>Git che si avvia e non termina mai da solo.</summary>
    public static FakeGit Hanging() => new(Path) { hangs = true };

    public Task<IGitProcessOutcome> ReadAsync(GitProcessRequest request, CancellationToken cancellation)
    {
        Requests.Add(request);
        cancellation.ThrowIfCancellationRequested();
        if (hangs) return Task.Delay(Timeout.Infinite, cancellation).ContinueWith<IGitProcessOutcome>(
            _ => throw new OperationCanceledException(cancellation), TaskScheduler.Default);
        return Task.FromResult(outcome ?? throw new InvalidOperationException("git must not be started."));
    }
}
