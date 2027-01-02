using Deprecabile.GitGui.Infrastructure;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class GitEnvironmentTests
{
    [TestMethod]
    public void ForReading_EmptyEnvironment_SetsTheControlledVariables() => AssertSame(new()
    {
        ["GIT_TERMINAL_PROMPT"] = "0",
        ["GIT_ASKPASS"] = "",
        ["GIT_EDITOR"] = ":",
        ["GIT_SEQUENCE_EDITOR"] = ":",
        ["GIT_LITERAL_PATHSPECS"] = "1",
        ["LC_ALL"] = "C",
        ["GIT_OPTIONAL_LOCKS"] = "0",
        ["GIT_LFS_SKIP_SMUDGE"] = "1",
    }, GitEnvironment.ForReading(new Dictionary<string, string>()));

    [TestMethod]
    [DataRow("GIT_EDITOR", ":")]
    [DataRow("git_editor", ":")]
    [DataRow("GIT_ASKPASS", "")]
    public void ForReading_InheritedValue_IsReplaced(string name, string expected)
    {
        var environment = GitEnvironment.ForReading(new Dictionary<string, string> { [name] = "inherited" });

        Assert.AreEqual(expected, environment[name]);
        Assert.HasCount(1, environment.Keys.Where(key => key.Equals(name, StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    [DataRow("GIT_ALLOW_PROTOCOL")]
    [DataRow("git_allow_protocol")]
    public void ForReading_InheritedAllowedProtocols_AreRemoved(string name) => Assert.DoesNotContain("GIT_ALLOW_PROTOCOL",
        GitEnvironment.ForReading(new Dictionary<string, string> { [name] = "ssh" }).Keys.Select(key => key.ToUpperInvariant()));

    [TestMethod]
    public void ForReading_UnrelatedVariable_IsKept() => Assert.AreEqual("http://proxy",
        GitEnvironment.ForReading(new Dictionary<string, string> { ["HTTPS_PROXY"] = "http://proxy" })["HTTPS_PROXY"]);

    private static void AssertSame(Dictionary<string, string> expected, IReadOnlyDictionary<string, string> actual) =>
        Assert.AreSequenceEqual(expected.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToList(),
            actual.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToList());
}
