namespace Sentry.Unity.Android;

public static class SentryNative
{
	[Nullable(1)]
	internal static Action ReinstallSentryNativeBackendStrategy; //Field offset: 0x0

	private static SentryNative() { }

	public static void ReinstallBackend() { }

	private static void sentry_reinstall_backend() { }

}

