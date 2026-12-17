namespace Sentry.Unity.Android;

[Nullable(0)]
[NullableContext(1)]
public static class SentryNativeAndroid
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public SentryUnityOptions options; //Field offset: 0x10
		[Nullable(0)]
		public ISentryUnityInfo sentryUnityInfo; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <Configure>b__0() { }

		internal void <Configure>b__1() { }

	}

	[Nullable(2)]
	internal static IJniExecutor JniExecutor; //Field offset: 0x0
	internal static ISentryJava SentryJava; //Field offset: 0x8

	private static SentryNativeAndroid() { }

	public static void Close(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo) { }

	internal static void Close(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo, RuntimePlatform platform) { }

	public static void Configure(SentryUnityOptions options, ISentryUnityInfo sentryUnityInfo) { }

}

