using Deprecabile.GitGui.Presentation;

namespace Deprecabile.GitGui.Tests;

[TestClass]
public sealed class CommandTests
{
    [TestMethod]
    public void Execute_DisabledCommand_DoesNothing()
    {
        var executed = false;

        new Command(() => executed = true, () => false).Execute(null);

        Assert.IsFalse(executed);
    }

    [TestMethod]
    public async Task ExecuteAsync_WhileRunning_DoesNotStartAgain()
    {
        var gate = new TaskCompletionSource();
        var starts = 0;
        var command = new AsyncCommand(() => { starts++; return gate.Task; }, () => true);
        List<bool> states = [];
        command.CanExecuteChanged += (_, _) => states.Add(command.CanExecute(null));

        var first = command.ExecuteAsync();
        Assert.IsTrue(command.IsRunning);
        await command.ExecuteAsync();
        gate.SetResult();
        await first;

        Assert.AreEqual(1, starts);
        Assert.IsFalse(command.IsRunning);
        Assert.AreSequenceEqual([false, true], states);
    }

    [TestMethod]
    public async Task ExecuteAsync_Failure_IsReportedAndTheCommandCanRunAgain()
    {
        var command = new AsyncCommand(() => throw new InvalidOperationException("boom"), () => true);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(command.ExecuteAsync);

        Assert.IsTrue(command.CanExecute(null));
    }
}
