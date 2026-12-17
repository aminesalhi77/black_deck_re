namespace Sentry.Unity;

[NullableContext(1)]
public interface ISentryUnityInfo
{

	public bool IL2CPP
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public Il2CppMethods Il2CppMethods
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public bool get_IL2CPP() { }

	[NullableContext(2)]
	public Il2CppMethods get_Il2CppMethods() { }

	public string GetDebugImageType(RuntimePlatform platform) { }

	public bool IsKnownPlatform() { }

	public bool IsLinux() { }

	public bool IsNativeSupportEnabled(SentryUnityOptions options, RuntimePlatform platform) { }

	public bool IsSupportedBySentryNative(RuntimePlatform platform) { }

}

