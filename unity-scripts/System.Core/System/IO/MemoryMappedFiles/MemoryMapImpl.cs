namespace System.IO.MemoryMappedFiles;

internal static class MemoryMapImpl
{
	private unsafe static IntPtr OpenHandleInternal(IntPtr handle, char* mapName, int mapName_length, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options, out int error)
	{
		capacity = default;
		error = default;
		return (IntPtr)0;
	}

	internal static void CloseMapping(IntPtr handle)
	{
	}

	internal static void Flush(IntPtr file_handle)
	{
	}

	internal static void ConfigureHandleInheritability(IntPtr handle, HandleInheritability inheritability)
	{
	}

	internal static bool Unmap(IntPtr mmap_handle)
	{
		return false;
	}

	private static int MapInternal(IntPtr handle, long offset, ref long size, MemoryMappedFileAccess access, out IntPtr mmap_handle, out IntPtr base_address)
	{
		mmap_handle = default;
		base_address = default;
		return 0;
	}

	internal static void Map(IntPtr handle, long offset, ref long size, MemoryMappedFileAccess access, out IntPtr mmap_handle, out IntPtr base_address)
	{
		mmap_handle = default;
		base_address = default;
	}

	private static Exception CreateException(int error, string path)
	{
		return null;
	}

	private static int StringLength(string a)
	{
		return 0;
	}

	private static void CheckString(string name, string value)
	{
	}

	internal static IntPtr OpenHandle(IntPtr handle, string mapName, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options)
	{
		capacity = default;
		return (IntPtr)0;
	}
}
