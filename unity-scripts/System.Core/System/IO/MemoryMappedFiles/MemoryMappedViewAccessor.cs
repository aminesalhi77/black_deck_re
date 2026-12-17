using Microsoft.Win32.SafeHandles;

namespace System.IO.MemoryMappedFiles;

public sealed class MemoryMappedViewAccessor : UnmanagedMemoryAccessor
{
	private MemoryMappedView m_view;

	public SafeMemoryMappedViewHandle SafeMemoryMappedViewHandle => null;

	public long PointerOffset => 0L;

	internal MemoryMappedViewAccessor(MemoryMappedView view)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public void Flush()
	{
	}
}
