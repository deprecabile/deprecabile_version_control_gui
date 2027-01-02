namespace Deprecabile.GitGui.Presentation;

/// <summary>Modalità richiesta dalla riga di comando.</summary>
/// <param name="VerifyInstall">Prova tecnica del pacchetto, senza interazione con l'utente.</param>
public sealed record StartupOptions(bool VerifyInstall)
{
    public static StartupOptions Parse(IReadOnlyList<string> arguments) =>
        new(VerifyInstall: arguments is ["--verify-install"]);
}
