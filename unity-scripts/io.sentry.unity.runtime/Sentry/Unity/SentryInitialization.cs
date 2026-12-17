using UnityEngine;

namespace Sentry.Unity;

public static class SentryInitialization
{
	public static ISpan InitSpan;

	public static ISpan SubSystemRegistrationSpan;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	public static void Init()
	{
	}

	private static void SetupNativeSdk(SentryUnityOptions options, SentryUnityInfo unityInfo)
	{
	}

	private static void SetupStartupTracing(SentryUnityOptions options)
	{
	}
}
