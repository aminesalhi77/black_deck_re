namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeGssNameHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public static SafeGssNameHandle CreatePrincipal(string name) { }

	public static SafeGssNameHandle CreateUser(string name) { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}

