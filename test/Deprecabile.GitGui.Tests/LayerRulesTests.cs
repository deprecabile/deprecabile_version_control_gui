using Deprecabile.GitGui.Tests.Rules;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class LayerRulesTests
{
    private static readonly SourceFile Infrastructure = new("Infrastructure/Probe.cs", """
        namespace Deprecabile.GitGui.Infrastructure;
        public sealed class Probe { public static Probe Create() => new(); public int Value => 1; }
        """);

    private static readonly SourceFile Application = new("Application/Gateway.cs", """
        namespace Deprecabile.GitGui.Application;
        public static class Gateway { public static string Name => ""; }
        """);

    [TestMethod]
    public void Library_CurrentSources_RespectTheLayers() => AssertNone(
        LayerRules.FindLibraryViolations(RepositoryFiles.ReadAll(RepositoryFiles.Library, ".cs")));

    [TestMethod]
    public void App_CurrentSources_UseOnlyTheAllowedLayers() => AssertNone(LayerRules.FindAppViolations(
        RepositoryFiles.ReadAll(RepositoryFiles.App, ".cs"),
        RepositoryFiles.ReadAll(RepositoryFiles.App, ".xaml"),
        RepositoryFiles.ReadAll(RepositoryFiles.Library, ".cs")));

    [TestMethod]
    [DataRow("object M() => new Deprecabile.GitGui.Infrastructure.Probe();", DisplayName = "Qualified name in a body")]
    [DataRow("int M() => Deprecabile.GitGui.Infrastructure.Probe.Create().Value;", DisplayName = "Inferred type")]
    [DataRow("void M() { System.Collections.Generic.List<Deprecabile.GitGui.Infrastructure.Probe> x = []; }",
        DisplayName = "Generic argument")]
    public void Library_ForbiddenLayerInAMethodBody_IsReported(string member)
    {
        var source = new SourceFile("Presentation/View.cs",
            $"namespace Deprecabile.GitGui.Presentation; public sealed class View {{ {member} }}");

        var violations = LayerRules.FindLibraryViolations([Infrastructure, source]);

        Assert.IsNotEmpty(violations);
        StringAssert.Contains(violations[0], "Presentation/View.cs(1)");
        StringAssert.Contains(violations[0], "Presentation -> Infrastructure");
    }

    [TestMethod]
    public void Library_ForbiddenLayerBehindAUsing_IsReported()
    {
        var source = new SourceFile("Domain/Rule.cs", """
            using Deprecabile.GitGui.Infrastructure;
            namespace Deprecabile.GitGui.Domain;
            public sealed class Rule { bool M() { var probe = Probe.Create(); return probe is null; } }
            """);

        Assert.IsNotEmpty(LayerRules.FindLibraryViolations([Infrastructure, source]));
    }

    [TestMethod]
    public void Library_AllowedLayer_IsAccepted()
    {
        var source = new SourceFile("Presentation/View.cs", """
            using Deprecabile.GitGui.Application;
            namespace Deprecabile.GitGui.Presentation;
            public sealed class View { string M() => Gateway.Name; }
            """);

        AssertNone(LayerRules.FindLibraryViolations([Application, source]));
    }

    [TestMethod]
    [DataRow("namespace Deprecabile.GitGui; class Stray;")]
    [DataRow("namespace Deprecabile.GitGui.Helpers; class Stray;")]
    [DataRow("class Stray;")]
    public void Library_TypeOutsideTheLayers_IsReported(string text) =>
        Assert.IsNotEmpty(LayerRules.FindLibraryViolations([new SourceFile("Stray.cs", text)]));

    [TestMethod]
    [DataRow("System.Windows.Window")]
    [DataRow("System.Windows.Media.Color")]
    public void Library_WpfType_IsReported(string type) => Assert.IsNotEmpty(LayerRules.FindLibraryViolations(
        [new SourceFile("Presentation/View.cs",
            $"namespace Deprecabile.GitGui.Presentation; class View {{ object? M() => default({type}); }}")]));

    [TestMethod]
    public void App_ForbiddenLayerInCode_IsReported()
    {
        var source = new SourceFile("App/Shell.cs",
            "namespace Deprecabile.GitGui.App; class Shell { object M() => Deprecabile.GitGui.Infrastructure.Probe.Create(); }");

        Assert.IsNotEmpty(LayerRules.FindAppViolations([source], [], [Infrastructure]));
    }

    [TestMethod]
    public void App_ForbiddenLayerInMarkup_IsReported()
    {
        var markup = new SourceFile("App/Shell.xaml",
            """<Window xmlns:a="clr-namespace:Deprecabile.GitGui.Application;assembly=Deprecabile.GitGui.Core" />""");

        Assert.IsNotEmpty(LayerRules.FindAppViolations([], [markup], [Application]));
    }

    private static void AssertNone(IReadOnlyList<string> violations) =>
        Assert.IsEmpty(violations, string.Join(Environment.NewLine, violations));
}
