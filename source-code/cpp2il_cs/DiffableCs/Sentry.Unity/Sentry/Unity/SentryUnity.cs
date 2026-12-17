namespace Sentry.Unity;

public static class SentryUnity
{
	internal enum CrashedLastRun
	{
		Unknown = 0,
		DidNotCrash = 1,
		Crashed = 2,
	}

	[Nullable(2)]
	private static SentryUnitySdk UnitySdk; //Field offset: 0x0

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public static void Close() { }

	public static CrashedLastRun GetLastRunState() { }

	[NullableContext(1)]
	public static void Init(Action<SentryUnityOptions> sentryUnityOptionsConfigure) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NullableContext(1)]
	public static void Init(SentryUnityOptions options) { }

}

