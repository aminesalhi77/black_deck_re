using Microsoft.Win32.SafeHandles;

namespace System.Net.Security;

internal sealed class SafeFreeNegoCredentials : SafeFreeCredentials
{
	private SafeGssCredHandle _credential;

	private readonly bool _isNtlmOnly;

	private readonly string _userName;

	private readonly bool _isDefault;

	public SafeGssCredHandle GssCredential => null;

	public bool IsNtlmOnly => false;

	public string UserName => null;

	public bool IsDefault => false;

	public override bool IsInvalid => false;

	public SafeFreeNegoCredentials(bool isNtlmOnly, string username, string password, string domain)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
