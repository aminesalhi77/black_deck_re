namespace System.Net.Security;

internal static class SSPIHandleCache
{
	private static SafeCredentialReference[] s_cacheSlots;

	private static int s_current;

	internal static void CacheCredential(SafeFreeCredentials newHandle)
	{
	}
}
