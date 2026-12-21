namespace Clicker.Core;

/// <summary>
/// Clicks immediately on start, then waits the current session interval between clicks.
/// Interval updates apply on the next wait.
/// </summary>
public sealed class ClickLoop : IDisposable
{
    private readonly ClickSession _session;
    private readonly IClickSink _sink;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;
    private readonly object _gate = new();
    private CancellationTokenSource? _cts;
    private Task? _runTask;

    public ClickLoop(
        ClickSession session,
        IClickSink sink,
        Func<TimeSpan, CancellationToken, Task>? delay = null)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _sink = sink ?? throw new ArgumentNullException(nameof(sink));
        _delay = delay ?? Task.Delay;
    }

    public bool IsActive
    {
        get
        {
            lock (_gate)
            {
                return _cts is { IsCancellationRequested: false };
            }
        }
    }

    public void Start()
    {
        lock (_gate)
        {
            if (_cts is { IsCancellationRequested: false })
            {
                return;
            }

            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            _runTask = Task.Run(() => RunAsync(token), token);
        }
    }

    public void Stop()
    {
        CancellationTokenSource? cts;
        Task? runTask;
        lock (_gate)
        {
            cts = _cts;
            runTask = _runTask;
            _cts = null;
            _runTask = null;
        }

        if (cts is null)
        {
            return;
        }

        cts.Cancel();
        try
        {
            runTask?.GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
        }
        catch (AggregateException ex) when (ex.InnerExceptions.All(e => e is OperationCanceledException))
        {
        }
        finally
        {
            cts.Dispose();
        }
    }

    public bool Toggle()
    {
        if (IsActive)
        {
            Stop();
            _session.Stop();
            return false;
        }

        _session.Start();
        Start();
        return true;
    }

    private async Task RunAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                _sink.LeftClickAtCurrentCursor();
                var wait = _session.Interval.Value;
                await _delay(wait, token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
    }

    public void Dispose() => Stop();
}
