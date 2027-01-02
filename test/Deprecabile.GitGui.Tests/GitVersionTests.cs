using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class GitVersionTests
{
    /// <summary>Output di <c>git --version</c> di Git for Windows 2.56.1.</summary>
    private const string CapturedOutput = "git version 2.56.1.windows.2\n";

    [TestMethod]
    [Requirement("UI-01")]
    public void Parse_CapturedOutput_ReturnsTheVersion() =>
        Assert.AreEqual(new GitVersion(2, 56, "2.56.1.windows.2"), GitVersionParser.Parse(CapturedOutput));

    // Righe sintetiche, nelle forme usate dalle diverse distribuzioni di git.
    [TestMethod]
    [Requirement("UI-01")]
    [DataRow("git version 2.40.0", 2, 40, "2.40.0")]
    [DataRow("git version 2.41.0.rc1.windows.1\r\n", 2, 41, "2.41.0.rc1.windows.1")]
    [DataRow("git version 2.50.GIT\n", 2, 50, "2.50.GIT")]
    [DataRow("git version 2.40-custom\n", 2, 40, "2.40-custom")]
    [DataRow("git version 3.0\n", 3, 0, "3.0")]
    [DataRow("git version 2.39.5 (Apple Git-154)\n", 2, 39, "2.39.5")]
    public void Parse_VersionWithSuffix_KeepsNumbersAndText(string output, int major, int minor, string text) =>
        Assert.AreEqual(new GitVersion(major, minor, text), GitVersionParser.Parse(output));

    [TestMethod]
    [Requirement("UI-02")]
    [DataRow("")]
    [DataRow("2.56.1")]
    [DataRow("git version")]
    [DataRow("git version unknown")]
    [DataRow("git version 2")]
    [DataRow("git version 2.x")]
    [DataRow("git version 99999999999.1")]
    [DataRow("warning: something\ngit version 2.56.1")]
    public void Parse_UnexpectedOutput_ReturnsNothing(string output) => Assert.IsNull(GitVersionParser.Parse(output));

    [TestMethod]
    [Requirement("UI-01")]
    [DataRow(1, 99, false)]
    [DataRow(2, 9, false)]
    [DataRow(2, 39, false)]
    [DataRow(2, 40, true)]
    [DataRow(2, 41, true)]
    [DataRow(3, 0, true)]
    public void IsSupported_Version_ComparesWithTheMinimum(int major, int minor, bool supported) =>
        Assert.AreEqual(supported, new GitVersion(major, minor, $"{major}.{minor}").IsSupported);
}
