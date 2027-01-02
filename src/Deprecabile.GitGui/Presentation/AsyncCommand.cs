using System.Windows.Input;

namespace Deprecabile.GitGui.Presentation;

/// <summary>Comando asincrono che non si può avviare di nuovo mentre è in esecuzione.</summary>
public sealed class AsyncCommand(Func<Task> execute, Func<bool> canExecute) : ICommand
{
    public event EventHandler? CanExecuteChanged;

    public bool IsRunning { get; private set; }

    public bool CanExecute(object? parameter) => !IsRunning && canExecute();

    // WPF chiama Execute come un gestore di eventi: async void porta un errore imprevisto al gestore globale dell'app.
    public async void Execute(object? parameter) => await ExecuteAsync();

    internal async Task ExecuteAsync()
    {
        if (!CanExecute(null)) return;
        IsRunning = true;
        Refresh();
        try
        {
            await execute();
        }
        finally
        {
            IsRunning = false;
            Refresh();
        }
    }

    internal void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
