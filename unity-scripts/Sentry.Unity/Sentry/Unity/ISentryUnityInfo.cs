using UnityEngine;

namespace Sentry.Unity;

public interface ISentryUnityInfo
{
	bool IL2CPP { get; }

	Il2CppMethods? Il2CppMethods { get; }

	bool IsKnownPlatform();

	bool IsLinux();

	bool IsNativeSupportEnabled(SentryUnityOptions options, RuntimePlatform platform);

	bool IsSupportedBySentryNative(RuntimePlatform platform);

	string GetDebugImageType(RuntimePlatform platform);
}
