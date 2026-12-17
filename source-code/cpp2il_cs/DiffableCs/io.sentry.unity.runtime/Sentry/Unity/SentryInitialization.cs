namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public static class SentryInitialization
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public ITransactionTracer runtimeStartTransaction; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal void <SetupStartupTracing>b__0(Scope scope) { }

	}

	public static ISpan InitSpan; //Field offset: 0x0
	public static ISpan SubSystemRegistrationSpan; //Field offset: 0x8

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	public static void Init() { }

	private static void SetupNativeSdk(SentryUnityOptions options, SentryUnityInfo unityInfo) { }

	private static void SetupStartupTracing(SentryUnityOptions options) { }

}

