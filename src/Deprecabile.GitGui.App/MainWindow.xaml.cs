using System.Windows;
using Deprecabile.GitGui.Composition;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

public sealed partial class MainWindow : Window
{
    public MainWindow(ViewModelFactory factory)
    {
        InitializeComponent();
        // I Settings si aprono davanti a questa finestra, che quindi deve esistere prima del suo ViewModel.
        ViewModel = factory.CreateMainWindow(new SettingsDialog(this));
        DataContext = ViewModel;
        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }

    public MainWindowViewModel ViewModel { get; }
}
