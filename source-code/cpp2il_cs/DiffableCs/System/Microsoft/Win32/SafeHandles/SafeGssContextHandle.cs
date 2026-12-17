namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeGssContextHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public SafeGssContextHandle() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}

