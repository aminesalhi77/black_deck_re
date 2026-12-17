namespace System.Reflection.Internal;

internal sealed class NativeHeapMemoryBlock : AbstractMemoryBlock
{
	private sealed class DisposableData : CriticalDisposableObject
	{
		private IntPtr _pointer; //Field offset: 0x10

		public Byte* Pointer
		{
			 get { } //Length: 12
		}

		public DisposableData(int size) { }

		public Byte* get_Pointer() { }

		protected virtual void Release() { }

	}

	private readonly DisposableData _data; //Field offset: 0x10
	private readonly int _size; //Field offset: 0x18

	public virtual Byte* Pointer
	{
		 get { } //Length: 32
	}

	public virtual int Size
	{
		 get { } //Length: 8
	}

	internal NativeHeapMemoryBlock(int size) { }

	public virtual void Dispose() { }

	public virtual Byte* get_Pointer() { }

	public virtual int get_Size() { }

}

