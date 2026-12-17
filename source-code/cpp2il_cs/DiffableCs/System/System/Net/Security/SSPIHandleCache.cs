namespace System.Net.Security;

internal static class SSPIHandleCache
{
	private static SafeCredentialReference[] s_cacheSlots; //Field offset: 0x0
	private static int s_current; //Field offset: 0x8

	private static SSPIHandleCache() { }

	internal static void CacheCredential(SafeFreeCredentials newHandle) { }

}

