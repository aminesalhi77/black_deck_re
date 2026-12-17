namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class Signal : IDisposable
{
	private readonly object _lock; //Field offset: 0x10
	private readonly SemaphoreSlim _semaphore; //Field offset: 0x18

	public Signal(bool isReleasedInitially = false) { }

	public override void Dispose() { }

	public void Release() { }

	public Task WaitAsync(CancellationToken cancellationToken = null) { }

}

