using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class StartupOptionsTests
{
    [TestMethod]
    public void Parse_WithoutArguments_OpensTheApplication() =>
        Assert.IsFalse(StartupOptions.Parse([]).VerifyInstall);

    [TestMethod]
    public void Parse_VerifyInstallAlone_RequestsTheTechnicalCheck() =>
        Assert.IsTrue(StartupOptions.Parse(["--verify-install"]).VerifyInstall);

    [TestMethod]
    [DataRow("--VERIFY-INSTALL")]
    [DataRow("verify-install")]
    [DataRow("C:/some folder")]
    public void Parse_OtherArgument_OpensTheApplication(string argument) =>
        Assert.IsFalse(StartupOptions.Parse([argument]).VerifyInstall);

    [TestMethod]
    public void Parse_VerifyInstallWithOtherArguments_OpensTheApplication() =>
        Assert.IsFalse(StartupOptions.Parse(["--verify-install", "extra"]).VerifyInstall);
}
