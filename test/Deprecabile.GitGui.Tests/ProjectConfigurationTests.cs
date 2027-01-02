using System.Xml.Linq;
using Deprecabile.GitGui.Tests.Rules;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class ProjectConfigurationTests
{
    private const string LibraryProject = RepositoryFiles.Library + "/Deprecabile.GitGui.csproj";
    private const string AppProject = RepositoryFiles.App + "/Deprecabile.GitGui.App.csproj";
    private const string RemoteTests = "test/Deprecabile.GitGui.RemoteTests/Deprecabile.GitGui.RemoteTests.csproj";

    [TestMethod]
    public void Library_Project_DoesNotTargetWindowsOrWpf()
    {
        var project = Load(LibraryProject);

        Assert.AreEqual("net11.0", Property(project, "TargetFramework"));
        Assert.IsNull(Property(project, "UseWPF"));
        Assert.IsEmpty(project.Descendants("FrameworkReference"));
    }

    [TestMethod]
    public void App_Project_IsAWpfWindowsExecutable()
    {
        var project = Load(AppProject);

        Assert.AreEqual("WinExe", Property(project, "OutputType"));
        Assert.AreEqual("net11.0-windows", Property(project, "TargetFramework"));
        Assert.AreEqual("true", Property(project, "UseWPF"));
        Assert.AreEqual("Deprecabile.GitGui", Property(project, "AssemblyName"));
    }

    [TestMethod]
    public void App_Project_HasAnApplicationIcon()
    {
        var icon = Property(Load(AppProject), "ApplicationIcon");

        Assert.AreEqual("../../img/logo.ico", icon);
        Assert.IsTrue(RepositoryFiles.Exists($"{RepositoryFiles.App}/{icon}"));
    }

    [TestMethod]
    [DataRow(LibraryProject, "Markdig")]
    [DataRow(AppProject, "AvalonEdit")]
    public void Production_Packages_AreOnlyTheAllowedOnes(string path, string allowed) =>
        Assert.IsEmpty(Load(path).Descendants("PackageReference")
            .Select(package => (string?)package.Attribute("Include")).Where(name => name != allowed));

    [TestMethod]
    public void RemoteTests_Project_StaysOutOfTheSolution()
    {
        Assert.IsTrue(RepositoryFiles.Exists(RemoteTests));
        Assert.DoesNotContain("RemoteTests", RepositoryFiles.Read("Deprecabile.GitGui.slnx"));
    }

    [TestMethod]
    [Requirement("UI-12")]
    public void Production_Localization_IsNotAvailable()
    {
        Assert.AreEqual("en", Property(Load(AppProject), "SatelliteResourceLanguages"));
        Assert.ThrowsExactly<InvalidOperationException>(() => RepositoryFiles.ReadAll("src", ".resx"));
    }

    [TestMethod]
    [Requirement("UI-05")]
    public void App_Startup_HasNoSingleInstanceMechanism()
    {
        string[] mechanisms = ["Mutex", "Semaphore", "EventWaitHandle", "NamedPipeServerStream",
            "NamedPipeClientStream", "GetProcessesByName", "FindWindow"];

        var used = RepositoryFiles.ReadAll("src", ".cs")
            .SelectMany(file => CSharpSyntaxTree.ParseText(file.Text).GetRoot().DescendantNodes())
            .OfType<SimpleNameSyntax>().Select(name => name.Identifier.ValueText).Intersect(mechanisms);

        Assert.IsEmpty(used);
    }

    private static XDocument Load(string path) => XDocument.Parse(RepositoryFiles.Read(path));

    private static string? Property(XDocument project, string name) =>
        project.Descendants(name).SingleOrDefault()?.Value;
}
