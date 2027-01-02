namespace Deprecabile.GitGui.GitTests;

[TestClass]
public sealed class ProbeTests
{
    [TestMethod]
    public void Probe_TemporaryCheck_Fails() => Assert.AreEqual(4, int.Parse("5"));
}
