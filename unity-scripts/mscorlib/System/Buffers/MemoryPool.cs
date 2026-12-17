namespace System.Buffers;

public abstract class MemoryPool<T> : IDisposable
{
	private static readonly MemoryPool<T> s_shared;

	public static MemoryPool<T> Shared => null;

	public abstract int MaxBufferSize { get; }

	public abstract IMemoryOwner<T> Rent(int minBufferSize = -1);

	public void Dispose()
	{
	}

	protected abstract void Dispose(bool disposing);
}
