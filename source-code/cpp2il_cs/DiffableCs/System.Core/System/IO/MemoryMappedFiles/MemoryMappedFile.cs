namespace System.IO.MemoryMappedFiles;

public class MemoryMappedFile : IDisposable
{
	private FileStream stream; //Field offset: 0x10
	private bool keepOpen; //Field offset: 0x18
	private SafeMemoryMappedFileHandle handle; //Field offset: 0x20

	private MemoryMappedFile() { }

	public static MemoryMappedFile CreateFromFile(FileStream fileStream, string mapName, long capacity, MemoryMappedFileAccess access, HandleInheritability inheritability, bool leaveOpen) { }

	public MemoryMappedViewAccessor CreateViewAccessor(long offset, long size, MemoryMappedFileAccess access) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	internal static FileAccess GetFileAccess(MemoryMappedFileAccess access) { }

}

