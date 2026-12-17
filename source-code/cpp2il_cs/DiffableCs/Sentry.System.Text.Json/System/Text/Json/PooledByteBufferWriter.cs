namespace System.Text.Json;

internal sealed class PooledByteBufferWriter : IBufferWriter<Byte>, IDisposable
{
	private Byte[] _rentedBuffer; //Field offset: 0x10
	private int _index; //Field offset: 0x18

	public ReadOnlyMemory<Byte> WrittenMemory
	{
		 get { } //Length: 160
	}

	public PooledByteBufferWriter(int initialCapacity) { }

	public override void Advance(int count) { }

	private void CheckAndResizeBuffer(int sizeHint) { }

	private void ClearHelper() { }

	public override void Dispose() { }

	public ReadOnlyMemory<Byte> get_WrittenMemory() { }

	public override Memory<Byte> GetMemory(int sizeHint = 0) { }

}

