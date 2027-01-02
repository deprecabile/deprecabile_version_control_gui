using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Deprecabile.GitGui.Tests.Rules;

/// <summary>
/// Verifica le dipendenze tra strati di doc/architettura.md §2.1. Usa il modello semantico del compilatore,
/// che conosce anche i tipi dedotti nei corpi dei metodi e mai nominati nel testo.
/// </summary>
internal static partial class LayerRules
{
    private const string RootNamespace = "Deprecabile.GitGui";
    private const string AppLayer = "App";

    private static readonly Dictionary<string, string[]> Allowed = new()
    {
        ["Domain"] = [],
        ["Application"] = ["Domain"],
        ["Infrastructure"] = ["Domain"],
        ["Presentation"] = ["Application", "Domain"],
        ["Composition"] = ["Domain", "Application", "Infrastructure", "Presentation"],
        [AppLayer] = ["Composition", "Presentation", "Domain"],
    };

    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Preview);

    private static readonly SyntaxTree ImplicitUsings = CSharpSyntaxTree.ParseText("""
        global using System;
        global using System.Collections.Generic;
        global using System.IO;
        global using System.Linq;
        global using System.Net.Http;
        global using System.Threading;
        global using System.Threading.Tasks;
        """, ParseOptions);

    // Le librerie di produzione si analizzano dai sorgenti, mai dall'assembly già compilato.
    private static readonly List<PortableExecutableReference> References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
        .Where(path => !Path.GetFileName(path).StartsWith(RootNamespace, StringComparison.OrdinalIgnoreCase))
        .Select(path => MetadataReference.CreateFromFile(path)).ToList();

    public static IReadOnlyList<string> FindLibraryViolations(IReadOnlyList<SourceFile> library)
    {
        var compilation = Compile(library);
        // Un tipo che il compilatore non trova senza WPF è un tipo WPF, oppure un buco del controllo.
        var unresolved = compilation.GetDiagnostics()
            .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).Select(diagnostic => diagnostic.ToString());
        return library.SelectMany(file => FindViolations(compilation, file)).Concat(unresolved).Distinct().ToList();
    }

    public static IReadOnlyList<string> FindAppViolations(
        IReadOnlyList<SourceFile> app, IReadOnlyList<SourceFile> markup, IReadOnlyList<SourceFile> library)
    {
        // I tipi WPF restano irrisolti: qui interessano solo quelli della libreria.
        var compilation = Compile([.. app, .. library]);
        var fromMarkup =
            from file in markup
            from Match match in NamespaceInMarkup().Matches(file.Text)
            let layer = match.Groups[1].Value
            where layer != AppLayer && !Allowed[AppLayer].Contains(layer)
            select $"{file.Path}: {AppLayer} -> {layer}";
        return app.SelectMany(file => FindViolations(compilation, file)).Concat(fromMarkup).Distinct().ToList();
    }

    private static CSharpCompilation Compile(IReadOnlyList<SourceFile> files) => CSharpCompilation.Create("Sources",
        files.Select(file => CSharpSyntaxTree.ParseText(file.Text, ParseOptions, file.Path)).Append(ImplicitUsings),
        References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

    private static IEnumerable<string> FindViolations(CSharpCompilation compilation, SourceFile file)
    {
        var tree = compilation.SyntaxTrees.Single(tree => tree.FilePath == file.Path);
        var model = compilation.GetSemanticModel(tree);
        var root = tree.GetCompilationUnitRoot();

        foreach (var type in root.DescendantNodes().Where(node => node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax))
            if (LayerOf(NamespaceOf(type)) is null)
                yield return $"{Location(type)}: type outside the layers";

        foreach (var node in root.DescendantNodes())
        {
            // Una direttiva using appartiene allo strato dichiarato nel file.
            var layer = LayerOf(NamespaceOf(node) ?? NamespaceOf(root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault()));
            if (layer is null) continue;

            var symbol = model.GetSymbolInfo(node).Symbol;
            var used = new[] { symbol, symbol?.ContainingType, model.GetTypeInfo(node).Type }
                .SelectMany(Namespaces).Select(LayerOf).OfType<string>().Distinct();
            foreach (var target in used)
                if (target != layer && !Allowed[layer].Contains(target))
                    yield return $"{Location(node)}: {layer} -> {target}";
        }

        string Location(SyntaxNode node) =>
            $"{file.Path}({node.GetLocation().GetLineSpan().StartLinePosition.Line + 1})";
    }

    private static string? NamespaceOf(SyntaxNode? node)
    {
        var names = node?.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Select(part => part.Name.ToString()).Reverse().ToList();
        return names is { Count: > 0 } ? string.Join('.', names) : null;
    }

    private static IEnumerable<string> Namespaces(ISymbol? symbol) => symbol switch
    {
        null => [],
        INamespaceSymbol space => [space.ToDisplayString()],
        IArrayTypeSymbol array => Namespaces(array.ElementType),
        INamedTypeSymbol { IsGenericType: true } type =>
            type.TypeArguments.SelectMany(Namespaces).Append(type.ContainingNamespace?.ToDisplayString() ?? ""),
        _ => [symbol.ContainingNamespace?.ToDisplayString() ?? ""],
    };

    private static string? LayerOf(string? space)
    {
        if (space is null || !space.StartsWith(RootNamespace + ".", StringComparison.Ordinal)) return null;
        var layer = space[(RootNamespace.Length + 1)..].Split('.')[0];
        return Allowed.ContainsKey(layer) ? layer : null;
    }

    [GeneratedRegex(@"clr-namespace:Deprecabile\.GitGui\.(\w+)")]
    private static partial Regex NamespaceInMarkup();
}
