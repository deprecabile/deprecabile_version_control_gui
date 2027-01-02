using System.Drawing;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Deprecabile.GitGui.Tests.Rules;

/// <summary>Trova i valori di colore, ammessi solo nel file del tema (doc/design_patterns.md §10).</summary>
internal static partial class ColorRules
{
    private static readonly HashSet<string> ColorNames = Enum.GetValues<KnownColor>()
        .Where(color => !Color.FromKnownColor(color).IsSystemColor).Select(color => color.ToString())
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static readonly HashSet<string> ColorMembers =
    [
        "Colors", "Brushes", "SystemColors", "SystemBrushes", "ColorConverter", "BrushConverter",
        "FromRgb", "FromArgb", "FromScRgb", "FromValues",
    ];

    public static IReadOnlyList<string> FindInMarkup(SourceFile file)
    {
        var values =
            from element in XDocument.Parse(file.Text, LoadOptions.SetLineInfo).Descendants()
            from value in ValuesOf(element)
            where IsColor(value.Property, value.Text.Trim())
            select $"{file.Path}({((System.Xml.IXmlLineInfo)element).LineNumber}): {value.Text.Trim()}";
        return values.ToList();
    }

    public static IReadOnlyList<string> FindInCode(SourceFile file)
    {
        var root = CSharpSyntaxTree.ParseText(file.Text).GetRoot();
        var members = root.DescendantNodes().OfType<SimpleNameSyntax>()
            .Where(name => ColorMembers.Contains(name.Identifier.ValueText)).Cast<SyntaxNode>();
        var literals = root.DescendantNodes().OfType<LiteralExpressionSyntax>()
            .Where(literal => literal.Token.Value is string text && Literal().IsMatch(text));
        return members.Concat(literals)
            .Select(node => $"{file.Path}({node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}): {node}").ToList();
    }

    private static IEnumerable<(string Property, string Text)> ValuesOf(XElement element)
    {
        foreach (var attribute in element.Attributes().Where(attribute => !attribute.IsNamespaceDeclaration))
        {
            // In un Setter la proprietà è indicata accanto al valore.
            var property = attribute.Name.LocalName == "Value" && element.Attribute("Property") is { } target
                ? target.Value : attribute.Name.LocalName;
            yield return (property, attribute.Value);
        }

        if (!element.HasElements) yield return (element.Name.LocalName, element.Value);
    }

    private static bool IsColor(string property, string value) =>
        Literal().IsMatch(value)
        || (value.StartsWith('{') && SystemMember().IsMatch(value))
        || (ColorProperty().IsMatch(property) && ColorNames.Contains(value));

    [GeneratedRegex(@"^(#([0-9a-f]{3}|[0-9a-f]{4}|[0-9a-f]{6}|[0-9a-f]{8})|sc#.+)$", RegexOptions.IgnoreCase)]
    private static partial Regex Literal();

    [GeneratedRegex(@"\b(Colors|Brushes|SystemColors|SystemBrushes)\.")]
    private static partial Regex SystemMember();

    [GeneratedRegex("(Background|Foreground|Brush|Color|Fill|Stroke|OpacityMask)$")]
    private static partial Regex ColorProperty();
}
