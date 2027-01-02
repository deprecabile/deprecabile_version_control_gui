using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests.Fakes;

/// <summary>Thread dell'interfaccia simulato: esegue subito, ma sa dire se un aggiornamento è passato da qui.</summary>
internal sealed class FakeUiDispatcher : IUiDispatcher
{
    public bool IsRunning { get; private set; }

    public Task InvokeAsync(Action action)
    {
        IsRunning = true;
        try { action(); }
        finally { IsRunning = false; }
        return Task.CompletedTask;
    }
}
