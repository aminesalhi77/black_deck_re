namespace System.IO.MemoryMappedFiles;

public sealed class MemoryMappedViewAccessor : UnmanagedMemoryAccessor
{
	private MemoryMappedView m_view; //Field offset: 0x30

	public long PointerOffset
	{
		 get { } //Length: 112
	}

	public SafeMemoryMappedViewHandle SafeMemoryMappedViewHandle
	{
		 get { } //Length: 24
	}

	internal MemoryMappedViewAccessor(MemoryMappedView view) { }

	protected virtual void Dispose(bool disposing) { }

	public void Flush() { }

	public long get_PointerOffset() { }

	public SafeMemoryMappedViewHandle get_SafeMemoryMappedViewHandle() { }

}

