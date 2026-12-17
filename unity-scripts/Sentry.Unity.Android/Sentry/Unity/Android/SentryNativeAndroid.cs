using UnityEngine;

namespace Sentry.Unity.Android;

public static class SentryNativeAndroid
{
	internal static IJniExecutor? JniExecutor;

	internal static ISentryJava SentryJava;

	public static void Configure(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo)
	{
	}

	public static void Close(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo)
	{
	}

	internal static void Close(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo, RuntimePlatform platform)
	{
	}
}
