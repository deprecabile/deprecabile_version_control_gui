namespace Deprecabile.GitGui.Presentation;

public sealed class MainWindowViewModel
{
    internal MainWindowViewModel(HomeViewModel home) => Home = home;

    public string Title => "Deprecabile Version Control GUI";

    /// <summary>Contenuto della finestra all'apertura.</summary>
    public HomeViewModel Home { get; }
}
