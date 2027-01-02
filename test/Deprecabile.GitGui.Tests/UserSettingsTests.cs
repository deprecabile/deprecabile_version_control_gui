using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class UserSettingsTests
{
    [TestMethod]
    [Requirement("UI-22")]
    public void Default_Values_AreTheSpecifiedOnes() =>
        Assert.AreEqual(new UserSettings(@"C:\", 10, 5, false), UserSettings.Default);

    [TestMethod]
    [Requirement("UI-22")]
    [DataRow(0, false)]
    [DataRow(1, true)]
    [DataRow(50, true)]
    [DataRow(51, false)]
    public void RecentRepositories_Range_IncludesItsLimits(int value, bool valid) =>
        Assert.AreEqual(valid, UserSettings.RecentRepositoriesRange.Contains(value));

    [TestMethod]
    [Requirement("UI-22")]
    [DataRow(0, false)]
    [DataRow(1, true)]
    [DataRow(100, true)]
    [DataRow(101, false)]
    public void LargeFileThreshold_Range_IncludesItsLimits(int value, bool valid) =>
        Assert.AreEqual(valid, UserSettings.LargeFileThresholdRange.Contains(value));

    [TestMethod]
    [Requirement("UI-22")]
    [DataRow("C:/dev", @"C:\dev")]
    [DataRow(@"C:\dev", @"C:\dev")]
    [DataRow("  D:/con spazi/è  ", @"D:\con spazi\è")]
    [DataRow("C:/", @"C:\")]
    [DataRow("//server/share", @"\\server\share")]
    public void ParseFolder_AbsolutePath_UsesWindowsSeparators(string text, string expected) =>
        Assert.AreEqual(expected, UserSettings.ParseFolder(text));

    [TestMethod]
    [Requirement("UI-22")]
    [DataRow("")]
    [DataRow("dev")]
    [DataRow("../dev")]
    [DataRow("/dev")]
    [DataRow("C:dev")]
    [DataRow("//")]
    [DataRow("//server")]
    [DataRow("//server/")]
    [DataRow("//./pipe")]
    [DataRow("C:\tdev")]
    [DataRow("C:/a\nb")]
    [DataRow("C:/a|b")]
    [DataRow("C:/a*")]
    [DataRow("C:/a:b")]
    [DataRow("\"C:/dev\"")]
    public void ParseFolder_InvalidPath_IsRejected(string text) => Assert.IsNull(UserSettings.ParseFolder(text));
}
