using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Deprecabile.GitGui.Composition;

namespace Deprecabile.GitGui.App;

/// <summary>
/// Prova tecnica del pacchetto: carica le risorse, apre le finestre fuori dallo schermo e controlla che
/// sfondo e testo vengano davvero disegnati. Un componente nativo mancante emerge qui e non dall'utente.
/// </summary>
internal static class InstallVerification
{
    public static void Run(ViewModelFactory factory)
    {
        var main = new MainWindow(factory);
        ShowOffScreen(main);
        var background = ((SolidColorBrush)main.FindResource("WindowBackground")).Color;
        // Render restituisce i canali nell'ordine blu, verde, rosso, alfa.
        if (!Render(main).Take(4).SequenceEqual([background.B, background.G, background.R, background.A]))
            throw new InvalidDataException("The main window was not drawn with the theme background.");

        AssertTextIsDrawn(main.Home.GitSummary);

        // Le preferenze non si leggono: la verifica non deve creare file nel profilo.
        var settings = new SettingsWindow(factory.CreateSettings());
        ShowOffScreen(settings);
        AssertTextIsDrawn(settings.InitialFolderLabel);

        var error = new UnexpectedErrorWindow(factory.CreateUnexpectedError(new InvalidDataException("Install check")));
        ShowOffScreen(error);
        AssertTextIsDrawn(error.MessageText);
    }

    private static void AssertTextIsDrawn(FrameworkElement text)
    {
        if (Render(text).All(channel => channel == 0)) throw new InvalidDataException($"{text.Name} was not drawn.");
    }

    private static void ShowOffScreen(Window window)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = window.Top = -32000;
        window.ShowActivated = window.ShowInTaskbar = false;
        window.Show();
        window.UpdateLayout();
    }

    private static byte[] Render(FrameworkElement element)
    {
        // Il margine sposterebbe il contenuto fuori dall'immagine: si disegna un'area ampia quanto l'elemento.
        var visual = new DrawingVisual();
        var area = new Rect(0, 0, element.ActualWidth, element.ActualHeight);
        using (var drawing = visual.RenderOpen())
            drawing.DrawRectangle(new VisualBrush(element), null, area);

        var bitmap = new RenderTargetBitmap((int)area.Width, (int)area.Height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var stride = bitmap.PixelWidth * 4;
        var pixels = new byte[stride * bitmap.PixelHeight];
        bitmap.CopyPixels(pixels, stride, 0);
        return pixels;
    }
}
