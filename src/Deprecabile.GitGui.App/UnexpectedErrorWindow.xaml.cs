using System.Windows;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

public sealed partial class UnexpectedErrorWindow : Window
{
    public UnexpectedErrorWindow(UnexpectedErrorViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }
}
