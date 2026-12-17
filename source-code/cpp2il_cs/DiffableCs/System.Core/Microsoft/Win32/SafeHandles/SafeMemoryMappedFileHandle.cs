namespace Microsoft.Win32.SafeHandles;

public sealed class SafeMemoryMappedFileHandle : SafeHandleZeroOrMinusOneIsInvalid
{

	public SafeMemoryMappedFileHandle(IntPtr preexistingHandle, bool ownsHandle) { }

	protected virtual bool ReleaseHandle() { }

}

