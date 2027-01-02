using System.Windows.Threading;
using Deprecabile.GitGui.Domain;

namespace Deprecabile.GitGui.App;

internal sealed class WpfUiDispatcher(Dispatcher dispatcher) : IUiDispatcher
{
    public Task InvokeAsync(Action action) => dispatcher.InvokeAsync(action).Task;
}
