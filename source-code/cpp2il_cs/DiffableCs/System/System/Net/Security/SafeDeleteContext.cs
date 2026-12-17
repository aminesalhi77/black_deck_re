namespace System.Net.Security;

internal abstract class SafeDeleteContext : SafeHandle
{
	private SafeFreeCredentials _credential; //Field offset: 0x20

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	protected SafeDeleteContext(SafeFreeCredentials credential) { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}

