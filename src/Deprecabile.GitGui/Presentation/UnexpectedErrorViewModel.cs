namespace Deprecabile.GitGui.Presentation;

/// <summary>Errore non previsto, intercettato al confine dell'app.</summary>
public sealed class UnexpectedErrorViewModel(Exception error)
{
    public string Title => "Unexpected error";

    public string Message => "Something went wrong. The details below can help to report the problem.";

    public string Details { get; } = error.ToString();
}
