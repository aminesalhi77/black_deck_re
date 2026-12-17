namespace Microsoft.Win32.SafeHandles;

public sealed class SafeMemoryMappedViewHandle : SafeBuffer
{
	private IntPtr mmap_handle; //Field offset: 0x28

	internal SafeMemoryMappedViewHandle(IntPtr mmap_handle, IntPtr base_address, long size) { }

	internal void Flush() { }

	protected virtual bool ReleaseHandle() { }

}

