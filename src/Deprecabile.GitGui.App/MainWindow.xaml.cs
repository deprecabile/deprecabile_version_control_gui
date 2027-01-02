using System.Windows;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

public sealed partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }
}
