namespace System.Reflection.Internal;

internal sealed class ExternalMemoryBlock : AbstractMemoryBlock
{
	private readonly object _memoryOwner; //Field offset: 0x10
	private Byte* _buffer; //Field offset: 0x18
	private int _size; //Field offset: 0x20

	public virtual Byte* Pointer
	{
		 get { } //Length: 8
	}

	public virtual int Size
	{
		 get { } //Length: 8
	}

	public ExternalMemoryBlock(object memoryOwner, Byte* buffer, int size) { }

	public virtual void Dispose() { }

	public virtual Byte* get_Pointer() { }

	public virtual int get_Size() { }

}

