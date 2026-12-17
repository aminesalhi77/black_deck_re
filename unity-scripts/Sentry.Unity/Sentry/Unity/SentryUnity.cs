using System;
using System.ComponentModel;

namespace Sentry.Unity;

public static class SentryUnity
{
	public enum CrashedLastRun
	{
		Unknown = 0,
		DidNotCrash = 1,
		Crashed = 2
	}

	private static SentryUnitySdk? UnitySdk;

	public static void Init(Action<SentryUnityOptions> sentryUnityOptionsConfigure)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void Init(SentryUnityOptions options)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void Close()
	{
	}

	public static CrashedLastRun GetLastRunState()
	{
		return CrashedLastRun.Unknown;
	}
}
