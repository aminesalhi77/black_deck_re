using Microsoft.Win32.SafeHandles;

namespace System.Net.Security;

internal sealed class SafeDeleteNegoContext : SafeDeleteContext
{
	private SafeGssNameHandle _targetName;

	private SafeGssContextHandle _context;

	private bool _isNtlmUsed;

	public SafeGssNameHandle TargetName => null;

	public bool IsNtlmUsed => false;

	public SafeGssContextHandle GssContext => null;

	public SafeDeleteNegoContext(SafeFreeNegoCredentials credential, string targetName)
		: base(null)
	{
	}

	public void SetGssContext(SafeGssContextHandle context)
	{
	}

	public void SetAuthenticationPackage(bool isNtlmUsed)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}
}
