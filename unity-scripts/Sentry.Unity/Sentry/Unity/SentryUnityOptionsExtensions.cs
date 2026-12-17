using Sentry.Unity.Integrations;

namespace Sentry.Unity;

public static class SentryUnityOptionsExtensions
{
	public static bool ShouldInitializeSdk(this SentryUnityOptions? options)
	{
		return false;
	}

	internal static bool ShouldInitializeSdk(this SentryUnityOptions? options, IApplication? application = null)
	{
		return false;
	}

	internal static bool IsValid(this SentryUnityOptions options)
	{
		return false;
	}

	internal static void SetupLogging(this SentryUnityOptions options)
	{
	}

	internal static void AddIl2CppExceptionProcessor(this SentryUnityOptions options, ISentryUnityInfo unityInfo)
	{
	}

	public static void DisableUnityApplicationLoggingIntegration(this SentryUnityOptions options)
	{
	}

	public static void DisableAnrIntegration(this SentryUnityOptions options)
	{
	}

	public static void DisableBadGatewayExceptionFilter(this SentryUnityOptions options)
	{
	}

	public static void DisableWebExceptionFilter(this SentryUnityOptions options)
	{
	}

	public static void DisableSocketExceptionFilter(this SentryUnityOptions options)
	{
	}
}
