namespace Deprecabile.GitGui.GitTests;

[TestClass]
public sealed class ProbeTests
{
    [TestMethod]
    public void Probe_TemporaryCheck_Fails() => Assert.DoesNotContain("2.40.", System.Diagnostics.FileVersionInfo.GetVersionInfo(GitSandbox.GitPath).ProductVersion ?? "");
}
