namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class ProbeTests
{
    [TestMethod]
    public void Probe_TemporaryCheck_Passes() => Assert.AreEqual(4, int.Parse("4"));
}
