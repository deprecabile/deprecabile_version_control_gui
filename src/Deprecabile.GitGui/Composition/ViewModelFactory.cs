using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.Composition;

/// <summary>Unico punto in cui si costruiscono gli oggetti della libreria.</summary>
public sealed class ViewModelFactory
{
    public MainWindowViewModel CreateMainWindow() => new();

    public UnexpectedErrorViewModel CreateUnexpectedError(Exception error) => new(error);
}
