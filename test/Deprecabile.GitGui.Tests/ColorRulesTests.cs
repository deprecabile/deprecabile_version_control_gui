using Deprecabile.GitGui.Tests.Rules;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class ColorRulesTests
{
    private const string Theme = RepositoryFiles.App + "/Theme/Theme.xaml";

    [TestMethod]
    [Requirement("UI-18")]
    public void App_CurrentSources_DefineColorsOnlyInTheTheme()
    {
        var violations = RepositoryFiles.ReadAll(RepositoryFiles.App, ".xaml")
            .Where(file => file.Path != Theme).SelectMany(ColorRules.FindInMarkup)
            .Concat(RepositoryFiles.ReadAll(RepositoryFiles.App, ".cs").SelectMany(ColorRules.FindInCode))
            .ToList();

        Assert.IsEmpty(violations, string.Join(Environment.NewLine, violations));
    }

    [TestMethod]
    [Requirement("UI-18")]
    public void App_CurrentTheme_IsTheOnlyResourceDictionary()
    {
        var dictionaries = RepositoryFiles.ReadAll(RepositoryFiles.App, ".xaml")
            .Where(file => ColorRules.FindInMarkup(file).Count > 0).Select(file => file.Path).ToList();

        Assert.AreSequenceEqual([Theme], dictionaries);
        StringAssert.Contains(RepositoryFiles.Read($"{RepositoryFiles.App}/App.xaml"),
            """<ResourceDictionary Source="Theme/Theme.xaml" />""");
    }

    [TestMethod]
    [DataRow("""<Window Background="#1E1F22" />""")]
    [DataRow("""<Window Background="#FFF" />""")]
    [DataRow("""<Window Tag="sc#1,0,0,0" />""")]
    [DataRow("""<TextBlock Foreground="red" />""")]
    [DataRow("""<TextBlock TextElement.Foreground="Red" />""")]
    [DataRow("""<Border BorderBrush="Transparent" />""")]
    [DataRow("""<Setter Property="Background" Value="Red" />""")]
    [DataRow("""<Setter Property="Control.Background" Value="Red" />""")]
    [DataRow("""<SolidColorBrush>Red</SolidColorBrush>""")]
    [DataRow("""<Border Background="{x:Static SystemColors.ControlBrush}" />""")]
    [DataRow("""<Border Background="{DynamicResource {x:Static SystemColors.ControlBrushKey}}" />""")]
    public void Markup_ColorValue_IsReported(string element) =>
        Assert.HasCount(1, ColorRules.FindInMarkup(Markup(element)));

    [TestMethod]
    [DataRow("""<Border Background="{StaticResource WindowBackground}" />""")]
    [DataRow("""<TextBlock Text="Red" />""")]
    [DataRow("""<TextBlock>Red</TextBlock>""")]
    [DataRow("""<Setter Property="Tag" Value="Red" />""")]
    public void Markup_WithoutColorValue_IsAccepted(string element) =>
        Assert.IsEmpty(ColorRules.FindInMarkup(Markup(element)));

    [TestMethod]
    [DataRow("var x = Colors.Red;")]
    [DataRow("var x = System.Windows.Media.Brushes.Red;")]
    [DataRow("var x = SystemColors.ControlBrush;")]
    [DataRow("var x = Color.FromRgb(1, 2, 3);")]
    [DataRow("var x = Color.FromArgb(1, 2, 3, 4);")]
    [DataRow("var x = ColorConverter.ConvertFromString(name);")]
    [DataRow("var x = new BrushConverter();")]
    [DataRow("var x = \"#1E1F22\";")]
    public void Code_ColorValue_IsReported(string statement) =>
        Assert.HasCount(1, ColorRules.FindInCode(Code(statement)));

    [TestMethod]
    public void Code_StaticImportOfColors_IsReported() => Assert.HasCount(1, ColorRules.FindInCode(
        new SourceFile("View.cs", "using static System.Windows.Media.Colors;")));

    [TestMethod]
    [DataRow("var x = (SolidColorBrush)FindResource(\"WindowBackground\");")]
    [DataRow("var x = \"#1 in the list\";")]
    [DataRow("var x = brush.Color;")]
    public void Code_WithoutColorValue_IsAccepted(string statement) =>
        Assert.IsEmpty(ColorRules.FindInCode(Code(statement)));

    private static SourceFile Markup(string element) => new("View.xaml",
        $"""
        <Root xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">{element}</Root>
        """);

    private static SourceFile Code(string statement) => new("View.cs", $"class View {{ void M() {{ {statement} }} }}");
}
