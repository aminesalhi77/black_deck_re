namespace System.Buffers;

internal sealed class ArrayMemoryPool<T> : MemoryPool<T>
{
	private sealed class ArrayMemoryPoolBuffer : IMemoryOwner<T>, IDisposable
	{
		private T[] _array;

		public Memory<T> Memory => default;

		public ArrayMemoryPoolBuffer(int size)
		{
		}

		public void Dispose()
		{
		}
	}

	public sealed override int MaxBufferSize => 0;

	public sealed override IMemoryOwner<T> Rent(int minimumBufferSize = -1)
	{
		return null;
	}

	protected sealed override void Dispose(bool disposing)
	{
	}
}
