using System;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeMemoryMappedViewHandle : SafeBuffer
{
	private IntPtr mmap_handle;

	internal SafeMemoryMappedViewHandle(IntPtr mmap_handle, IntPtr base_address, long size)
		: base(ownsHandle: false)
	{
	}

	internal void Flush()
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
