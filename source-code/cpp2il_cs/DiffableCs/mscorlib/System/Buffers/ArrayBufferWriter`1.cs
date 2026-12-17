namespace System.Buffers;

public sealed class ArrayBufferWriter : IBufferWriter<T>
{
	private T[] _buffer; //Field offset: 0x0
	private int _index; //Field offset: 0x0

	public int FreeCapacity
	{
		 get { } //Length: 36
	}

	public ReadOnlyMemory<T> WrittenMemory
	{
		 get { } //Length: 60
	}

	public ReadOnlySpan<T> WrittenSpan
	{
		 get { } //Length: 132
	}

	public ArrayBufferWriter`1() { }

	public ArrayBufferWriter`1(int initialCapacity) { }

	public override void Advance(int count) { }

	private void CheckAndResizeBuffer(int sizeHint) { }

	public int get_FreeCapacity() { }

	public ReadOnlyMemory<T> get_WrittenMemory() { }

	public ReadOnlySpan<T> get_WrittenSpan() { }

	public override Span<T> GetSpan(int sizeHint = 0) { }

	private static void ThrowInvalidOperationException_AdvancedTooFar(int capacity) { }

}

