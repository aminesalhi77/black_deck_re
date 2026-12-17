namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class AnrIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public IHub hub; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal void <Register>b__0(object _, ApplicationNotRespondingException e) { }

	}

	private static readonly object Lock; //Field offset: 0x0
	[Nullable(2)]
	private static AnrWatchDog Watchdog; //Field offset: 0x8
	private readonly SentryMonoBehaviour _monoBehaviour; //Field offset: 0x10

	private static AnrIntegration() { }

	public AnrIntegration(SentryMonoBehaviour monoBehaviour) { }

	public override void Register(IHub hub, SentryOptions sentryOptions) { }

}

