using System.Windows;
using System.Windows.Threading;
using Deprecabile.GitGui.Composition;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

public sealed partial class App : System.Windows.Application
{
    private readonly ViewModelFactory factory = new(new WpfUiDispatcher(Dispatcher.CurrentDispatcher));
    private readonly StartupOptions options = StartupOptions.Parse(Environment.GetCommandLineArgs()[1..]);
    private bool isReportingError;

    public App()
    {
        // La verifica del pacchetto non ha un utente davanti: un errore deve terminare il processo.
        if (options.VerifyInstall) return;

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        AppDomain.CurrentDomain.UnhandledException += OnFatalException;
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if (options.VerifyInstall)
        {
            InstallVerification.Run(factory);
            Shutdown(0);
            return;
        }

        ShowMainWindow();
    }

    private void ShowMainWindow()
    {
        var viewModel = factory.CreateMainWindow();
        var window = new MainWindow(viewModel);
        var closed = new CancellationTokenSource();
        window.Closed += (_, _) => closed.Cancel();
        // Il controllo di git comincia a finestra già visibile, così non ne ritarda la comparsa.
        window.ContentRendered += async (_, _) =>
        {
            try
            {
                await viewModel.Git.CheckAsync(closed.Token);
            }
            catch (OperationCanceledException) when (closed.IsCancellationRequested)
            {
                // La finestra è stata chiusa: il risultato non interessa più a nessuno.
            }
        };
        window.Show();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Un errore nato mentre se ne mostra un altro passa a OnFatalException, per non aprire finestre a catena.
        if (isReportingError) return;

        e.Handled = true;
        ShowError(e.Exception);
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();
        Dispatcher.BeginInvoke(() => throw e.Exception);
    }

    private void OnFatalException(object sender, UnhandledExceptionEventArgs e)
    {
        // L'interfaccia può essere inutilizzabile: resta solo la finestra di sistema.
        var error = factory.CreateUnexpectedError((Exception)e.ExceptionObject);
        MessageBox.Show($"{error.Message}\n\n{error.Details}", error.Title, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void ShowError(Exception exception)
    {
        isReportingError = true;
        try
        {
            var owner = MainWindow is { IsVisible: true } window ? window : null;
            // Senza una finestra utilizzabile non c'è nulla da cui proseguire, e il codice di uscita deve dirlo.
            if (owner is null) ShutdownMode = ShutdownMode.OnExplicitShutdown;
            new UnexpectedErrorWindow(factory.CreateUnexpectedError(exception)) { Owner = owner }.ShowDialog();
            if (owner is null) Shutdown(1);
        }
        finally
        {
            isReportingError = false;
        }
    }
}
