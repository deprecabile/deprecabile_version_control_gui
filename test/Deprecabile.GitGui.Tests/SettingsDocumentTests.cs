using System.Text;
using Deprecabile.GitGui.Application;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class SettingsDocumentTests
{
    private static readonly UserSettings Custom = new(@"D:\progetti è", 20, 50, true);

    [TestMethod]
    [Requirement("UI-14")]
    public void Write_Defaults_ListsEveryPreferenceInAReadableForm() => Assert.AreEqual("""
        {
          "initialFolder": "C:/",
          "recentRepositories": 10,
          "largeFileThresholdMB": 5,
          "wordWrap": false
        }

        """.ReplaceLineEndings("\n"), Encoding.UTF8.GetString(SettingsDocument.Write(UserSettings.Default)));

    [TestMethod]
    [Requirement("UI-10")]
    public void Write_ThenRead_ReturnsTheSameSettings()
    {
        var content = SettingsDocument.Write(Custom);

        StringAssert.Contains(Encoding.UTF8.GetString(content), "D:/progetti è");
        AssertValid(Custom, SettingsDocument.Read(content));
    }

    [TestMethod]
    [Requirement("UI-14")]
    public void Read_HandWrittenFile_AcceptsCommentsCommasAndBackslashes() => AssertValid(Custom, Read("""
        // Le mie preferenze
        {
          "wordWrap": true, /* comodo */
          "largeFileThresholdMB": 50,
          "recentRepositories": 20,
          "initialFolder": "D:\\progetti è",
        }
        """));

    [TestMethod]
    [Requirement("UI-14")]
    public void Read_ByteOrderMark_IsIgnored() => AssertValid(UserSettings.Default with { WordWrap = true },
        SettingsDocument.Read(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("""{"wordWrap": true}""")).ToArray()));

    [TestMethod]
    [Requirement("UI-14")]
    [DataRow("{}")]
    [DataRow("""{"unknown": 1}""")]
    public void Read_MissingPreference_UsesTheDefaultWithoutNotice(string text) => AssertValid(UserSettings.Default, Read(text));

    [TestMethod]
    [Requirement("UI-15")]
    [DataRow("initialFolder", "\"dev\"", "\"C:/\"")]
    [DataRow("initialFolder", "5", "\"C:/\"")]
    [DataRow("initialFolder", "null", "\"C:/\"")]
    [DataRow("initialFolder", "\"C:\\temp\"", "\"C:/\"", DisplayName = "A tab instead of a folder")]
    [DataRow("initialFolder", "\"C:/\\ud800\"", "\"C:/\"", DisplayName = "Unpaired surrogate")]
    [DataRow("recentRepositories", "0", "10")]
    [DataRow("recentRepositories", "51", "10")]
    [DataRow("recentRepositories", "\"20\"", "10")]
    [DataRow("recentRepositories", "2.5", "10")]
    [DataRow("recentRepositories", "99999999999", "10")]
    [DataRow("largeFileThresholdMB", "0", "5")]
    [DataRow("largeFileThresholdMB", "101", "5")]
    [DataRow("largeFileThresholdMB", "[5]", "5")]
    [DataRow("wordWrap", "\"true\"", "false")]
    [DataRow("wordWrap", "1", "false")]
    public void Read_InvalidValue_ReplacesOnlyThatOne(string key, string value, string defaultText)
    {
        var values = new Dictionary<string, string>
        {
            ["initialFolder"] = "\"D:/progetti è\"", ["recentRepositories"] = "20",
            ["largeFileThresholdMB"] = "50", ["wordWrap"] = "true",
            [key] = value,
        };
        var expected = key switch
        {
            "initialFolder" => Custom with { InitialFolder = UserSettings.Default.InitialFolder },
            "recentRepositories" => Custom with { RecentRepositories = UserSettings.Default.RecentRepositories },
            "largeFileThresholdMB" => Custom with { LargeFileThresholdMB = UserSettings.Default.LargeFileThresholdMB },
            _ => Custom with { WordWrap = UserSettings.Default.WordWrap },
        };

        var reading = Read("{" + string.Join(",", values.Select(pair => $"\"{pair.Key}\": {pair.Value}")) + "}");

        Assert.AreEqual(expected, reading?.Settings);
        Assert.AreSequenceEqual([new SettingReplaced(key, defaultText)], reading!.Replaced);
    }

    [TestMethod]
    [Requirement("UI-11")]
    [DataRow("")]
    [DataRow("{")]
    [DataRow("[]")]
    [DataRow("null")]
    [DataRow("{} {}")]
    [DataRow("not json")]
    [DataRow("""{"\ud800aaaaaaaaaaaaaaaaaaaaaaaa": 1}""", DisplayName = "Key that is not text")]
    [DataRow("""{"initialFolder": "C:\dev"}""", DisplayName = "Backslash that is not doubled")]
    public void Read_NotAnObject_IsUnreadable(string text) => Assert.IsNull(Read(text));

    [TestMethod]
    [Requirement("UI-11")]
    public void Read_InvalidUtf8_IsUnreadable() =>
        Assert.IsNull(SettingsDocument.Read(Encoding.Latin1.GetBytes("""{"initialFolder": "C:/è"}""")));

    private static SettingsReading? Read(string text) => SettingsDocument.Read(Encoding.UTF8.GetBytes(text));

    private static void AssertValid(UserSettings expected, SettingsReading? reading)
    {
        Assert.AreEqual(expected, reading?.Settings);
        Assert.IsEmpty(reading!.Replaced);
    }
}
