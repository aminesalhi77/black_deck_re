namespace Sentry.Unity;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SentryUnityOptionsExtensions
{

	[Extension]
	internal static void AddIl2CppExceptionProcessor(SentryUnityOptions options, ISentryUnityInfo unityInfo) { }

	[Extension]
	public static void DisableAnrIntegration(SentryUnityOptions options) { }

	[Extension]
	public static void DisableBadGatewayExceptionFilter(SentryUnityOptions options) { }

	[Extension]
	public static void DisableSocketExceptionFilter(SentryUnityOptions options) { }

	[Extension]
	public static void DisableUnityApplicationLoggingIntegration(SentryUnityOptions options) { }

	[Extension]
	public static void DisableWebExceptionFilter(SentryUnityOptions options) { }

	[Extension]
	internal static bool IsValid(SentryUnityOptions options) { }

	[Extension]
	internal static void SetupLogging(SentryUnityOptions options) { }

	[Extension]
	[NullableContext(2)]
	public static bool ShouldInitializeSdk(SentryUnityOptions options) { }

	[Extension]
	[NullableContext(2)]
	internal static bool ShouldInitializeSdk(SentryUnityOptions options, IApplication application = null) { }

}

