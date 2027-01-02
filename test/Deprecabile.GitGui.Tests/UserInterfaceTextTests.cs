using System.Globalization;
using Deprecabile.GitGui.Composition;
using Deprecabile.GitGui.Tests.Fakes;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class UserInterfaceTextTests
{
    private readonly ViewModelFactory factory = new(new FakeUiDispatcher());

    [TestMethod]
    [Requirement("UI-12")]
    [DataRow("en-US")]
    [DataRow("it-IT")]
    [DataRow("ja-JP")]
    public void MainWindowTitle_AnySystemLanguage_IsEnglish(string culture) => WithCulture(culture, () =>
        Assert.AreEqual("Deprecabile Version Control GUI", factory.CreateMainWindow(new FakeSettingsDialog()).Title));

    [TestMethod]
    [Requirement("UI-12")]
    [DataRow("en-US")]
    [DataRow("it-IT")]
    public void UnexpectedError_AnySystemLanguage_IsExplainedInEnglish(string culture) => WithCulture(culture, () =>
    {
        var error = factory.CreateUnexpectedError(new InvalidOperationException("boom"));

        Assert.AreEqual("Unexpected error", error.Title);
        Assert.AreEqual("Something went wrong. The details below can help to report the problem.", error.Message);
    });

    [TestMethod]
    public void UnexpectedErrorDetails_NestedException_KeepTypeMessageAndCause()
    {
        var error = factory.CreateUnexpectedError(
            new InvalidOperationException("outer problem", new IOException("inner problem")));

        StringAssert.Contains(error.Details, nameof(InvalidOperationException));
        StringAssert.Contains(error.Details, "outer problem");
        StringAssert.Contains(error.Details, nameof(IOException));
        StringAssert.Contains(error.Details, "inner problem");
    }

    private static void WithCulture(string name, Action assertions)
    {
        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
            assertions();
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }
}
