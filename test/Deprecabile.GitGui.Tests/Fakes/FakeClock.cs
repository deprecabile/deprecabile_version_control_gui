namespace Deprecabile.GitGui.Tests.Fakes;

/// <summary>Tempo che avanza solo su richiesta del test, per un timer alla volta.</summary>
internal sealed class FakeClock : TimeProvider
{
    private Timer? timer;

    /// <summary>Attesa chiesta dal codice in prova.</summary>
    public TimeSpan? Pending => timer?.Due;

    public void Elapse() => (timer ?? throw new InvalidOperationException("Nothing is waiting.")).Fire();

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
        timer = new Timer(() => callback(state), dueTime);

    private sealed class Timer(Action callback, TimeSpan due) : ITimer
    {
        public TimeSpan Due { get; private set; } = due;

        public void Fire() => callback();

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            Due = dueTime;
            return true;
        }

        public void Dispose() => Due = Timeout.InfiniteTimeSpan;

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
