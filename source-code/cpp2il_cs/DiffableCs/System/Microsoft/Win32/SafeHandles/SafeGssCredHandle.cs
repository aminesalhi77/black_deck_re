namespace Microsoft.Win32.SafeHandles;

internal class SafeGssCredHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	private SafeGssCredHandle() { }

	public static SafeGssCredHandle Create(string username, string password, bool isNtlmOnly) { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}

