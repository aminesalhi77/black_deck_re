namespace System.IO.MemoryMappedFiles;

internal class MemoryMappedView : IDisposable
{
	private SafeMemoryMappedViewHandle m_viewHandle; //Field offset: 0x10
	private long m_pointerOffset; //Field offset: 0x18
	private long m_size; //Field offset: 0x20
	private MemoryMappedFileAccess m_access; //Field offset: 0x28

	internal MemoryMappedFileAccess Access
	{
		internal get { } //Length: 8
	}

	internal bool IsClosed
	{
		internal get { } //Length: 24
	}

	internal long PointerOffset
	{
		internal get { } //Length: 8
	}

	internal long Size
	{
		internal get { } //Length: 8
	}

	internal SafeMemoryMappedViewHandle ViewHandle
	{
		internal get { } //Length: 8
	}

	private MemoryMappedView(SafeMemoryMappedViewHandle viewHandle, long pointerOffset, long size, MemoryMappedFileAccess access) { }

	internal static MemoryMappedView Create(IntPtr handle, long offset, long size, MemoryMappedFileAccess access) { }

	protected override void Dispose(bool disposing) { }

	public override void Dispose() { }

	public void Flush(IntPtr capacity) { }

	internal MemoryMappedFileAccess get_Access() { }

	internal bool get_IsClosed() { }

	internal long get_PointerOffset() { }

	internal long get_Size() { }

	internal SafeMemoryMappedViewHandle get_ViewHandle() { }

}

