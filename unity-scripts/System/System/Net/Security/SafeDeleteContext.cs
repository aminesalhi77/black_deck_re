using System.Runtime.InteropServices;

namespace System.Net.Security;

internal abstract class SafeDeleteContext : SafeHandle
{
	private SafeFreeCredentials _credential;

	public override bool IsInvalid => false;

	protected SafeDeleteContext(SafeFreeCredentials credential)
		: base((IntPtr)0, ownsHandle: false)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
