namespace System.ComponentModel;

public sealed class LicenseManager
{
	private static readonly object s_selfLock; //Field offset: 0x0
	private static LicenseContext s_context; //Field offset: 0x8
	private static object s_contextLockHolder; //Field offset: 0x10
	private static Hashtable s_providers; //Field offset: 0x18
	private static Hashtable s_providerInstances; //Field offset: 0x20
	private static readonly object s_internalSyncObject; //Field offset: 0x28

	public static LicenseContext CurrentContext
	{
		 get { } //Length: 440
		 set { } //Length: 400
	}

	public static LicenseUsageMode UsageMode
	{
		 get { } //Length: 164
	}

	private static LicenseManager() { }

	private LicenseManager() { }

	private static void CacheProvider(Type type, LicenseProvider provider) { }

	public static object CreateWithContext(Type type, LicenseContext creationContext) { }

	public static object CreateWithContext(Type type, LicenseContext creationContext, Object[] args) { }

	public static LicenseContext get_CurrentContext() { }

	public static LicenseUsageMode get_UsageMode() { }

	private static bool GetCachedNoLicenseProvider(Type type) { }

	private static LicenseProvider GetCachedProvider(Type type) { }

	private static LicenseProvider GetCachedProviderInstance(Type providerType) { }

	public static bool IsLicensed(Type type) { }

	public static bool IsValid(Type type) { }

	public static bool IsValid(Type type, object instance, out License license) { }

	public static void LockContext(object contextUser) { }

	public static void set_CurrentContext(LicenseContext value) { }

	public static void UnlockContext(object contextUser) { }

	public static void Validate(Type type) { }

	public static License Validate(Type type, object instance) { }

	private static bool ValidateInternal(Type type, object instance, bool allowExceptions, out License license) { }

	private static bool ValidateInternalRecursive(LicenseContext context, Type type, object instance, bool allowExceptions, out License license, out string licenseKey) { }

}

