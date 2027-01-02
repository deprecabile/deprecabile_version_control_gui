namespace Deprecabile.GitGui.Tests.Rules;

/// <summary>Un sorgente da controllare, con il percorso relativo alla radice del repository.</summary>
internal sealed record SourceFile(string Path, string Text);
