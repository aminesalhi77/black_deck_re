namespace System.IO.MemoryMappedFiles;

internal static class MemoryMapImpl
{

	private static void CheckString(string name, string value) { }

	internal static void CloseMapping(IntPtr handle) { }

	internal static void ConfigureHandleInheritability(IntPtr handle, HandleInheritability inheritability) { }

	private static Exception CreateException(int error, string path) { }

	internal static void Flush(IntPtr file_handle) { }

	internal static void Map(IntPtr handle, long offset, ref long size, MemoryMappedFileAccess access, out IntPtr mmap_handle, out IntPtr base_address) { }

	private static int MapInternal(IntPtr handle, long offset, ref long size, MemoryMappedFileAccess access, out IntPtr mmap_handle, out IntPtr base_address) { }

	internal static IntPtr OpenHandle(IntPtr handle, string mapName, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options) { }

	private static IntPtr OpenHandleInternal(IntPtr handle, Char* mapName, int mapName_length, out long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options, out int error) { }

	private static int StringLength(string a) { }

	internal static bool Unmap(IntPtr mmap_handle) { }

}

