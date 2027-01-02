namespace Deprecabile.GitGui.Domain;

/// <param name="Text">Versione completa, come la scrive git.</param>
internal sealed record GitVersion(int Major, int Minor, string Text)
{
    public const string MinimumText = "2.40";

    public bool IsSupported => (Major, Minor).CompareTo((2, 40)) >= 0;
}
