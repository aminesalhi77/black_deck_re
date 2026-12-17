namespace System.Buffers;

public sealed class ArrayBufferWriter<T> : IBufferWriter<T>
{
	private T[] _buffer;

	private int _index;

	public ReadOnlyMemory<T> WrittenMemory => default;

	public ReadOnlySpan<T> WrittenSpan => default;

	public int FreeCapacity => 0;

	public ArrayBufferWriter()
	{
	}

	public ArrayBufferWriter(int initialCapacity)
	{
	}

	public void Advance(int count)
	{
	}

	public Span<T> GetSpan(int sizeHint = 0)
	{
		return default;
	}

	private void CheckAndResizeBuffer(int sizeHint)
	{
	}

	private static void ThrowInvalidOperationException_AdvancedTooFar(int capacity)
	{
	}
}
