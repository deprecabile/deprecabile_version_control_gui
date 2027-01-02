using Deprecabile.GitGui.Domain;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.GitTests;

/// <summary>Le prove non hanno un thread dell'interfaccia: gli aggiornamenti si eseguono subito.</summary>
internal sealed class ImmediateDispatcher : IUiDispatcher
{
    public Task InvokeAsync(Action action)
    {
        action();
        return Task.CompletedTask;
    }
}

internal sealed class NoSettingsDialog : ISettingsDialog
{
    public void Show(SettingsViewModel settings) => throw new InvalidOperationException("The dialog was not expected.");
}
