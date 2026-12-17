namespace System.IO;

public class UnmanagedMemoryAccessor : IDisposable
{
	private SafeBuffer _buffer; //Field offset: 0x10
	private long _offset; //Field offset: 0x18
	private long _capacity; //Field offset: 0x20
	private FileAccess _access; //Field offset: 0x28
	private bool _isOpen; //Field offset: 0x2C
	private bool _canRead; //Field offset: 0x2D
	private bool _canWrite; //Field offset: 0x2E

	public long Capacity
	{
		 get { } //Length: 8
	}

	protected bool IsOpen
	{
		 get { } //Length: 8
	}

	protected UnmanagedMemoryAccessor() { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public long get_Capacity() { }

	protected bool get_IsOpen() { }

	protected void Initialize(SafeBuffer buffer, long offset, long capacity, FileAccess access) { }

}

