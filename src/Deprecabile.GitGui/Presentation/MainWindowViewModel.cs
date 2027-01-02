namespace Deprecabile.GitGui.Presentation;

public sealed class MainWindowViewModel
{
    internal MainWindowViewModel(GitStatusViewModel git) => Git = git;

    public string Title => "Deprecabile Version Control GUI";

    public GitStatusViewModel Git { get; }
}
