using Microsoft.Win32.SafeHandles;

namespace System.Net.Security;

internal sealed class SafeCredentialReference : CriticalHandleMinusOneIsInvalid
{
	internal SafeFreeCredentials Target;

	internal static SafeCredentialReference CreateReference(SafeFreeCredentials target)
	{
		return null;
	}

	private SafeCredentialReference(SafeFreeCredentials target)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
