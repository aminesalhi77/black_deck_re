namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal abstract class AnrWatchDog
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static EventHandler<ApplicationNotRespondingException> <>9__12_3; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <.ctor>b__12_3(object <p0>, ApplicationNotRespondingException <p1>) { }

	}

	public const string Mechanism = "MainThreadWatchdog"; //Field offset: 0x0
	protected readonly int DetectionTimeoutMs; //Field offset: 0x10
	protected readonly int SleepIntervalMs; //Field offset: 0x14
	[Nullable(2)]
	protected readonly IDiagnosticLogger Logger; //Field offset: 0x18
	protected readonly SentryMonoBehaviour MonoBehaviour; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<ApplicationNotRespondingException> OnApplicationNotResponding; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Paused>k__BackingField; //Field offset: 0x30

	internal event EventHandler<ApplicationNotRespondingException> OnApplicationNotResponding
	{
		[CompilerGenerated]
		internal add { } //Length: 176
		[CompilerGenerated]
		internal remove { } //Length: 176
	}

	protected private bool Paused
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal AnrWatchDog(IDiagnosticLogger logger, SentryMonoBehaviour monoBehaviour, TimeSpan detectionTimeout) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	[CompilerGenerated]
	private void <.ctor>b__12_1() { }

	[CompilerGenerated]
	private void <.ctor>b__12_2() { }

	[CompilerGenerated]
	internal void add_OnApplicationNotResponding(EventHandler<ApplicationNotRespondingException> value) { }

	[CompilerGenerated]
	protected bool get_Paused() { }

	[CompilerGenerated]
	internal void remove_OnApplicationNotResponding(EventHandler<ApplicationNotRespondingException> value) { }

	protected void Report() { }

	[CompilerGenerated]
	private void set_Paused(bool value) { }

	internal abstract void Stop(bool wait = false) { }

}

