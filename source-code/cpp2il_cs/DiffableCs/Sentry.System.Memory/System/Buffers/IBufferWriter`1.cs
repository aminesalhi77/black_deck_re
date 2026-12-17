namespace System.Buffers;

internal interface IBufferWriter
{

	public void Advance(int count) { }

	public Memory<T> GetMemory(int sizeHint = 0) { }

}

