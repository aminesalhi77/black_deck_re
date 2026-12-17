using System;
using System.Runtime.InteropServices;

namespace Sentry.Unity.Android;

public static class SentryNative
{
	internal static Action ReinstallSentryNativeBackendStrategy;

	public static void ReinstallBackend()
	{
	}

	[PreserveSig]
	private static extern void sentry_reinstall_backend();
}
