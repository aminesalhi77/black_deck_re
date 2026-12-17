namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class SentryUnitySdk
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public ContextWriter contextWriter; //Field offset: 0x10
		[Nullable(0)]
		public SentryUnityOptions options; //Field offset: 0x18
		[Nullable(0)]
		public Action<Task> <>9__2; //Field offset: 0x20

		public <>c__DisplayClass4_0() { }

		internal void <Init>b__0(Scope scope) { }

		[NullableContext(0)]
		internal void <Init>b__2(Task t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		[Nullable(0)]
		public Scope scope; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <Init>b__1() { }

	}

	private readonly SentryUnityOptions _options; //Field offset: 0x10
	private IDisposable _dotnetSdk; //Field offset: 0x18
	[Nullable(2)]
	private FileStream _lockFile; //Field offset: 0x20

	private SentryUnitySdk(SentryUnityOptions options) { }

	public void Close() { }

	public CrashedLastRun CrashedLastRun() { }

	internal static SentryUnitySdk Init(SentryUnityOptions options) { }

}

