namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Lightweight, zero-dependency multicast <see cref="IObservable{T}"/> implementation replacing
/// <c>System.Reactive.Subjects.Subject&lt;T&gt;</c>. Uses copy-on-write observer snapshots so
/// <see cref="OnNext"/> is lock-free and allocation-free.
/// </summary>
internal sealed class EventBroadcaster<T> : IObservable<T>, IDisposable
{
    private readonly object _gate = new();
    private volatile IObserver<T>[] _observers = [];
    private bool _completed;

    public IDisposable Subscribe(IObserver<T> observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        lock (_gate)
        {
            if (_completed)
            {
                observer.OnCompleted();
                return NoopDisposable.Instance;
            }

            var current = _observers;
            var next = new IObserver<T>[current.Length + 1];
            Array.Copy(current, next, current.Length);
            next[current.Length] = observer;
            _observers = next;
        }

        return new Subscription(this, observer);
    }

    public void OnNext(T value) => OnNext(value, onSubscriberError: null);

    public void OnNext(T value, Action<Exception>? onSubscriberError)
    {
        var snapshot = _observers;
        for (var i = 0; i < snapshot.Length; i++)
        {
            try
            {
                snapshot[i].OnNext(value);
            }
            catch (Exception ex)
            {
                onSubscriberError?.Invoke(ex);
            }
        }
    }

    public void OnCompleted() => OnCompleted(onSubscriberError: null);

    public void OnCompleted(Action<Exception>? onSubscriberError)
    {
        IObserver<T>[] snapshot;
        lock (_gate)
        {
            if (_completed)
                return;

            _completed = true;
            snapshot = _observers;
            _observers = [];
        }

        for (var i = 0; i < snapshot.Length; i++)
        {
            try
            {
                snapshot[i].OnCompleted();
            }
            catch (Exception ex)
            {
                onSubscriberError?.Invoke(ex);
            }
        }
    }

    public void Dispose() => OnCompleted();

    private void Unsubscribe(IObserver<T> observer)
    {
        lock (_gate)
        {
            if (_completed)
                return;

            var current = _observers;
            var index = Array.IndexOf(current, observer);
            if (index < 0)
                return;

            if (current.Length == 1)
            {
                _observers = [];
                return;
            }

            var next = new IObserver<T>[current.Length - 1];
            if (index > 0)
            {
                Array.Copy(current, 0, next, 0, index);
            }
            if (index < current.Length - 1)
            {
                Array.Copy(current, index + 1, next, index, current.Length - index - 1);
            }
            _observers = next;
        }
    }

    private sealed class Subscription(EventBroadcaster<T> owner, IObserver<T> observer) : IDisposable
    {
        private EventBroadcaster<T>? _owner = owner;
        private IObserver<T>? _observer = observer;

        public void Dispose()
        {
            var owner = Interlocked.Exchange(ref _owner, null);
            var observer = Interlocked.Exchange(ref _observer, null);
            if (owner is not null && observer is not null)
            {
                owner.Unsubscribe(observer);
            }
        }
    }

    private sealed class NoopDisposable : IDisposable
    {
        public static readonly NoopDisposable Instance = new();
        public void Dispose() { }
    }
}

/// <summary>
/// Convenience <see cref="IObservable{T}"/> subscription extensions replacing <c>System.Reactive</c>.
/// </summary>
public static class MusicAssistantObservableExtensions
{
    /// <summary>
    /// Subscribes delegate callbacks to an <see cref="IObservable{T}"/> stream without requiring <c>System.Reactive</c>.
    /// </summary>
    public static IDisposable Subscribe<T>(
        this IObservable<T> source,
        Action<T> onNext,
        Action<Exception>? onError = null,
        Action? onCompleted = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(onNext);
        return source.Subscribe(new ActionObserver<T>(onNext, onError, onCompleted));
    }

    private sealed class ActionObserver<T>(
        Action<T> onNext,
        Action<Exception>? onError,
        Action? onCompleted) : IObserver<T>
    {
        public void OnNext(T value) => onNext(value);
        public void OnError(Exception error) => onError?.Invoke(error);
        public void OnCompleted() => onCompleted?.Invoke();
    }
}
