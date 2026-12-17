namespace System.Reflection.Internal;

internal sealed class MemoryMappedFileBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private IDisposable _accessor; //Field offset: 0x10
		private SafeBuffer _safeBuffer; //Field offset: 0x18
		private Byte* _pointer; //Field offset: 0x20

		public Byte* Pointer
		{
			 get { } //Length: 8
		}

		public DisposableData(IDisposable accessor, SafeBuffer safeBuffer, long offset) { }

		public Byte* get_Pointer() { }

		protected virtual void Release() { }

	}

	private readonly DisposableData _data; //Field offset: 0x10
	private readonly int _size; //Field offset: 0x18

	public virtual Byte* Pointer
	{
		 get { } //Length: 28
	}

	public virtual int Size
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	internal MemoryMappedFileBlock(IDisposable accessor, SafeBuffer safeBuffer, long offset, int size) { }

	public virtual void Dispose() { }

	public virtual Byte* get_Pointer() { }

	public virtual int get_Size() { }

}

