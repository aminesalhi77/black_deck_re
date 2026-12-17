using Microsoft.Win32.SafeHandles;

namespace System.IO.MemoryMappedFiles;

public class MemoryMappedFile : IDisposable
{
	private FileStream stream;

	private bool keepOpen;

	private SafeMemoryMappedFileHandle handle;

	public static MemoryMappedFile CreateFromFile(FileStream fileStream, string mapName, long capacity, MemoryMappedFileAccess access, HandleInheritability inheritability, bool leaveOpen)
	{
		return null;
	}

	public MemoryMappedViewAccessor CreateViewAccessor(long offset, long size, MemoryMappedFileAccess access)
	{
		return null;
	}

	private MemoryMappedFile()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal static FileAccess GetFileAccess(MemoryMappedFileAccess access)
	{
		return (FileAccess)0;
	}
}
