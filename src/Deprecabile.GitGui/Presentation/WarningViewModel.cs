namespace Deprecabile.GitGui.Presentation;

/// <summary>Avviso che resta visibile finché l'utente non lo chiude.</summary>
public sealed class WarningViewModel
{
    internal WarningViewModel(string message, Action<WarningViewModel> dismiss)
    {
        Message = message;
        DismissCommand = new Command(() => dismiss(this), () => true);
    }

    public string Message { get; }

    public Command DismissCommand { get; }
}
