namespace Deprecabile.GitGui.Presentation;

/// <summary>Mostra i Settings e ritorna quando l'utente li chiude.</summary>
public interface ISettingsDialog
{
    void Show(SettingsViewModel settings);
}
