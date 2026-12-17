using System.Runtime.InteropServices;

namespace System.IO;

public class UnmanagedMemoryAccessor : IDisposable
{
	private SafeBuffer _buffer;

	private long _offset;

	private long _capacity;

	private FileAccess _access;

	private bool _isOpen;

	private bool _canRead;

	private bool _canWrite;

	public long Capacity => 0L;

	protected bool IsOpen => false;

	protected UnmanagedMemoryAccessor()
	{
	}

	protected void Initialize(SafeBuffer buffer, long offset, long capacity, FileAccess access)
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}
}
