namespace System.Net.Security;

internal sealed class SafeCredentialReference : CriticalHandleMinusOneIsInvalid
{
	internal SafeFreeCredentials Target; //Field offset: 0x20

	private SafeCredentialReference(SafeFreeCredentials target) { }

	internal static SafeCredentialReference CreateReference(SafeFreeCredentials target) { }

	protected virtual bool ReleaseHandle() { }

}

