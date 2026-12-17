using System.Buffers;

namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<byte>, IDisposable
{
	private byte[] _rentedBuffer;

	private int _index;

	public ReadOnlyMemory<byte> WrittenMemory => default;

	public PooledByteBufferWriter(int initialCapacity)
	{
	}

	private void ClearHelper()
	{
	}

	public void Dispose()
	{
	}

	public void Advance(int count)
	{
	}

	public Memory<byte> GetMemory(int sizeHint = 0)
	{
		return default;
	}

	private void CheckAndResizeBuffer(int sizeHint)
	{
	}
}
