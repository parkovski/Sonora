namespace Sonora.Utility;

public class ThrottleBase {
    protected long _wait;
    protected long _lastTick;

    public ThrottleBase(long wait) {
        _wait = wait;
        ResetTimer();
    }

    protected long NowMillisecs() {
        return DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
    }

    /// <summary>
    /// Reset the timer so that the next call to <see cref="Run"/> will invoke
    /// the action.
    /// </summary>
    public void ResetTimer() {
        _lastTick = NowMillisecs() - _wait;
    }
}

public class Throttle : ThrottleBase {
    Action? _action;

    /// <summary>
    /// Constructs a new Throttle and sets the timer so that the next call to
    /// <see cref="Run"/> will invoke the action.
    /// </summary>
    /// <param name="wait">The wait time between runs in milliseconds.</param>
    public Throttle(long wait)
        : base(wait)
    {}

    /// <summary>
    /// Constructs a new Throttle. Does not invoke the action. The timer is set
    /// so that the next call to <see cref="Run"/> will invoke the action.
    /// </summary>
    /// <param name="wait">The wait time between runs in milliseconds.</param>
    /// <param name="action">The action to run at each interval.</param>
    public Throttle(long wait, Action action)
        : base(wait)
    {
        _action = action;
    }

    public bool HasAction() {
        return _action != null;
    }

    /// <summary>
    /// Sets the action but does not run it. Setting a new action does not
    /// reset the timer.
    /// </summary>
    /// <param name="action">The new action to run at each interval.</param>
    public void SetAction(Action action) {
        _action = action;
    }

    /// <summary>
    /// Invoke the action if the wait time specified in the constructor has
    /// elapsed since the last run.
    /// </summary>
    public void Run() {
        var now = NowMillisecs();
        if (now >= _lastTick + _wait && _action is not null) {
            _action();
            // Recalculate time in case action took a long time.
            _lastTick = NowMillisecs();
        }
    }
}

public class Throttle<T> : ThrottleBase {
    Action<T>? _action;

    /// <summary>
    /// Constructs a new Throttle and sets the timer so that the next call to
    /// <see cref="Run"/> will invoke the action.
    /// </summary>
    /// <param name="wait">The wait time between runs in milliseconds.</param>
    public Throttle(long wait)
        : base(wait)
    {}

    /// <summary>
    /// Constructs a new Throttle. Does not invoke the action. The timer is set
    /// so that the next call to <see cref="Run"/> will invoke the action.
    /// </summary>
    /// <param name="wait">The wait time between runs in milliseconds.</param>
    /// <param name="action">The action to run at each interval.</param>
    public Throttle(long wait, Action<T> action)
        : base(wait)
    {
        _action = action;
    }

    public bool HasAction() {
        return _action != null;
    }

    /// <summary>
    /// Sets the action but does not run it. Setting a new action does not
    /// reset the timer.
    /// </summary>
    /// <param name="action">The new action to run at each interval.</param>
    public void SetAction(Action<T> action) {
        _action = action;
    }

    /// <summary>
    /// Invoke the action if the wait time specified in the constructor has
    /// elapsed since the last run.
    /// </summary>
    /// <param name="param">The parameter to pass to the action.</param>
    public void Run(T param) {
        var now = NowMillisecs();
        if (now >= _lastTick + _wait && _action is not null) {
            _action(param);
            // Recalculate time in case action took a long time.
            _lastTick = NowMillisecs();
        }
    }
}
