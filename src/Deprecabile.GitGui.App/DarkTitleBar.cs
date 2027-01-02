using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Deprecabile.GitGui.App;

/// <summary>Chiede a Windows la barra del titolo scura, qualunque sia il tema del sistema.</summary>
internal static class DarkTitleBar
{
    private const int UseImmersiveDarkMode = 20;

    public static void Apply(Window window)
    {
        var enabled = 1;
        // L'esito è solo estetico: le versioni di Windows senza l'attributo mantengono la barra di sistema.
        _ = DwmSetWindowAttribute(new WindowInteropHelper(window).Handle, UseImmersiveDarkMode, ref enabled, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
