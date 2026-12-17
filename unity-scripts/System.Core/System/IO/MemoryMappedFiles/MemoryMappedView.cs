using Microsoft.Win32.SafeHandles;

namespace System.IO.MemoryMappedFiles;

internal class MemoryMappedView : IDisposable
{
	private SafeMemoryMappedViewHandle m_viewHandle;

	private long m_pointerOffset;

	private long m_size;

	private MemoryMappedFileAccess m_access;

	internal SafeMemoryMappedViewHandle ViewHandle => null;

	internal long PointerOffset => 0L;

	internal long Size => 0L;

	internal MemoryMappedFileAccess Access => MemoryMappedFileAccess.ReadWrite;

	internal bool IsClosed => false;

	private MemoryMappedView(SafeMemoryMappedViewHandle viewHandle, long pointerOffset, long size, MemoryMappedFileAccess access)
	{
	}

	internal static MemoryMappedView Create(IntPtr handle, long offset, long size, MemoryMappedFileAccess access)
	{
		return null;
	}

	public void Flush(IntPtr capacity)
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}
}
