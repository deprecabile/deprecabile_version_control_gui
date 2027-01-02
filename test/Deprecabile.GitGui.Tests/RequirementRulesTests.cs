using Deprecabile.GitGui.Tests.Rules;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class RequirementRulesTests(TestContext context)
{
    [TestMethod]
    public void TestSuites_CurrentSources_UseOnlyDefinedRequirements()
    {
        var defined = RepositoryFiles.ReadAll("doc/to_be", ".md").SelectMany(RequirementRules.FindDefinitions).ToList();
        var usage = RepositoryFiles.ReadAll("test", ".cs").Select(RequirementRules.FindUsage).ToList();
        var used = usage.SelectMany(file => file.Ids).ToHashSet();

        var uncovered = defined.Where(id => !used.Contains(id)).ToList();
        context.WriteLine($"Requirements without tests: {uncovered.Count} of {defined.Count}");
        context.WriteLine(string.Join(", ", uncovered));

        Assert.IsNotEmpty(defined);
        Assert.IsEmpty(defined.GroupBy(id => id).Where(group => group.Count() > 1).Select(group => group.Key), "Duplicate IDs");
        Assert.IsEmpty(used.Except(defined), "Unknown IDs");
        Assert.IsEmpty(usage.SelectMany(file => file.Invalid), "IDs that are not literals");
    }

    [TestMethod]
    public void FindDefinitions_BoldIdAtTheStartOfAnItem_IsADefinition()
    {
        var specification = new SourceFile("01.md", """
            - **UI-01** — First.
              - **UI-02** — Nested.
            - Mentions **UI-03** later.
            See UI-04 and **UI-05**.
            """);

        Assert.AreSequenceEqual(["UI-01", "UI-02"], RequirementRules.FindDefinitions(specification));
    }

    [TestMethod]
    public void FindUsage_RequirementAttributes_ReturnsTheirIds()
    {
        var usage = RequirementRules.FindUsage(TestSource(
            """[TestMethod, Requirement("UI-01")] [Requirement("XX-99")] [RequirementAttribute("UI-02")]"""));

        Assert.AreSequenceEqual(["UI-01", "XX-99", "UI-02"], usage.Ids);
        Assert.IsEmpty(usage.Invalid);
    }

    [TestMethod]
    public void FindUsage_CommentedAttribute_IsIgnored() =>
        Assert.IsEmpty(RequirementRules.FindUsage(TestSource("""// [Requirement("UI-01")]""" + "\n")).Ids);

    [TestMethod]
    public void FindUsage_IdThatIsNotALiteral_IsInvalid() =>
        Assert.HasCount(1, RequirementRules.FindUsage(TestSource("[Requirement(SomeConstant)]")).Invalid);

    private static SourceFile TestSource(string attributes) =>
        new("SampleTests.cs", $"class SampleTests {{ {attributes} public void M() {{ }} }}");
}
