using System.Windows;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

public sealed partial class SettingsWindow : Window
{
    public SettingsWindow(SettingsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.Saved += (_, _) => Close();
        SourceInitialized += (_, _) => DarkTitleBar.Apply(this);
    }
}
