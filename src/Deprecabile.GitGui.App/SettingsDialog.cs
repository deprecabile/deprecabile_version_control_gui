using System.Windows;
using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.App;

/// <summary>Apre i Settings davanti alla finestra indicata, che resta bloccata finché non si chiudono.</summary>
internal sealed class SettingsDialog(Window owner) : ISettingsDialog
{
    public void Show(SettingsViewModel settings) => new SettingsWindow(settings) { Owner = owner }.ShowDialog();
}
