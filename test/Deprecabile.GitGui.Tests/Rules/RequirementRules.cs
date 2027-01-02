using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Deprecabile.GitGui.Tests.Rules;

/// <summary>Legge gli ID definiti nelle specifiche e quelli dichiarati dai test (doc/metodologia_tdd.md §4).</summary>
internal static partial class RequirementRules
{
    public static IReadOnlyList<string> FindDefinitions(SourceFile specification) =>
        Definition().Matches(specification.Text).Select(match => match.Groups[1].Value).ToList();

    public static RequirementUsage FindUsage(SourceFile testSource)
    {
        List<string> ids = [], invalid = [];
        foreach (var attribute in CSharpSyntaxTree.ParseText(testSource.Text).GetRoot().DescendantNodes().OfType<AttributeSyntax>())
        {
            var name = attribute.Name.ToString().Split('.')[^1];
            if (name is not ("Requirement" or "RequirementAttribute")) continue;

            if (attribute.ArgumentList?.Arguments is [{ Expression: LiteralExpressionSyntax { Token.Value: string id } }])
                ids.Add(id);
            else
                invalid.Add($"{testSource.Path}: {attribute}");
        }

        return new RequirementUsage(ids, invalid);
    }

    [GeneratedRegex(@"^[ \t]*- \*\*([A-Z]+-[0-9]+)\*\*", RegexOptions.Multiline)]
    private static partial Regex Definition();
}

/// <param name="Ids">ID dichiarati dai test.</param>
/// <param name="Invalid">Attributi il cui ID non è una costante letterale, e quindi non verificabile dai sorgenti.</param>
internal sealed record RequirementUsage(IReadOnlyList<string> Ids, IReadOnlyList<string> Invalid);
