using Clicker.Core;

namespace Clicker.Core.Tests;

public class ClickLoopTests
{
    [Fact]
    public async Task Toggle_clicks_immediately_then_waits_the_interval()
    {
        var session = new ClickSession();
        Assert.True(session.TrySetInterval("5", out _));
        var sink = new RecordingSink();
        var delay = new ControllableDelay();
        using var loop = new ClickLoop(session, sink, delay.WaitAsync);

        Assert.True(loop.Toggle());
        await sink.WaitForClicksAsync(1);
        await delay.WaitUntilArmedAsync();

        Assert.Equal(1, sink.Count);
        Assert.True(delay.LastWait.HasValue);
        Assert.Equal(TimeSpan.FromSeconds(5), delay.LastWait);
        Assert.True(session.IsRunning);

        delay.Release();
        await sink.WaitForClicksAsync(2);
        Assert.Equal(2, sink.Count);

        Assert.False(loop.Toggle());
        Assert.False(session.IsRunning);
        Assert.False(loop.IsActive);

        var afterStop = sink.Count;
        delay.Release();
        await Task.Delay(50);
        Assert.Equal(afterStop, sink.Count);
    }

    [Fact]
    public async Task Updated_interval_is_used_on_the_next_wait()
    {
        var session = new ClickSession();
        var sink = new RecordingSink();
        var delay = new ControllableDelay();
        using var loop = new ClickLoop(session, sink, delay.WaitAsync);

        loop.Toggle();
        await sink.WaitForClicksAsync(1);
        await delay.WaitUntilArmedAsync();
        Assert.Equal(TimeSpan.FromSeconds(5), delay.LastWait);

        Assert.True(session.TrySetInterval("2", out _));
        delay.Release();
        await sink.WaitForClicksAsync(2);
        await delay.WaitUntilArmedAsync();
        Assert.Equal(TimeSpan.FromSeconds(2), delay.LastWait);

        loop.Toggle();
    }

    private sealed class RecordingSink : IClickSink
    {
        private int _count;

        public int Count => Volatile.Read(ref _count);

        public void LeftClickAtCurrentCursor()
        {
            Interlocked.Increment(ref _count);
        }

        public async Task WaitForClicksAsync(int expected)
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (Count < expected)
            {
                if (DateTime.UtcNow > deadline)
                {
                    throw new TimeoutException($"Beklenen tıklama sayısı {expected}, gelen {Count}.");
                }

                await Task.Delay(10);
            }
        }
    }

    private sealed class ControllableDelay
    {
        private TaskCompletionSource? _pending;
        public TimeSpan? LastWait { get; private set; }

        public Task WaitAsync(TimeSpan delay, CancellationToken token)
        {
            LastWait = delay;
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            _pending = tcs;
            token.Register(() => tcs.TrySetCanceled(token));
            return tcs.Task;
        }

        public void Release() => _pending?.TrySetResult();

        public async Task WaitUntilArmedAsync()
        {
            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (LastWait is null || _pending is null || _pending.Task.IsCompleted)
            {
                if (DateTime.UtcNow > deadline)
                {
                    throw new TimeoutException("Gecikme beklemeye geçmedi.");
                }

                await Task.Delay(10);
            }
        }
    }
}
