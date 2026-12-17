namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlockProvider : MemoryBlockProvider
{
	private Byte* _memory; //Field offset: 0x10
	private int _size; //Field offset: 0x18

	public virtual int Size
	{
		 get { } //Length: 8
	}

	public ExternalMemoryBlockProvider(Byte* memory, int size) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int get_Size() { }

	[NullableContext(1)]
	protected virtual AbstractMemoryBlock GetMemoryBlockImpl(int start, int size) { }

	[NullableContext(1)]
	public virtual Stream GetStream(out StreamConstraints constraints) { }

}

