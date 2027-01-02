namespace Deprecabile.GitGui.Domain;

/// <summary>Esegue sul thread dell'interfaccia gli aggiornamenti dello stato osservabile.</summary>
public interface IUiDispatcher
{
    Task InvokeAsync(Action action);
}
