namespace Cysharp.Threading.Tasks;

public abstract class ChannelReader
{

	protected ChannelReader`1() { }

	[NullableContext(1)]
	public abstract IUniTaskAsyncEnumerable<T> ReadAllAsync(CancellationToken cancellationToken = null) { }

	[NullableContext(1)]
	public abstract bool TryRead(out T item) { }

	public abstract UniTask<Boolean> WaitToReadAsync(CancellationToken cancellationToken = null) { }

}

