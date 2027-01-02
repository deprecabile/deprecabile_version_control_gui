using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Deprecabile.GitGui.TestSupport;

/// <summary>Collega un test a un requisito di <c>doc/to_be</c> e ne permette il filtro con TestCategory.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
internal sealed class RequirementAttribute(string id) : TestCategoryBaseAttribute
{
    public override IList<string> TestCategories { get; } = [id];
}
