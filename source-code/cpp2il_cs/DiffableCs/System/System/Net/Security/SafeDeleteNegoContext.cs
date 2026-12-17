namespace System.Net.Security;

internal sealed class SafeDeleteNegoContext : SafeDeleteContext
{
	private SafeGssNameHandle _targetName; //Field offset: 0x28
	private SafeGssContextHandle _context; //Field offset: 0x30
	private bool _isNtlmUsed; //Field offset: 0x38

	public SafeGssContextHandle GssContext
	{
		 get { } //Length: 8
	}

	public bool IsNtlmUsed
	{
		 get { } //Length: 8
	}

	public SafeGssNameHandle TargetName
	{
		 get { } //Length: 8
	}

	public SafeDeleteNegoContext(SafeFreeNegoCredentials credential, string targetName) { }

	protected virtual void Dispose(bool disposing) { }

	public SafeGssContextHandle get_GssContext() { }

	public bool get_IsNtlmUsed() { }

	public SafeGssNameHandle get_TargetName() { }

	public void SetAuthenticationPackage(bool isNtlmUsed) { }

	public void SetGssContext(SafeGssContextHandle context) { }

}

