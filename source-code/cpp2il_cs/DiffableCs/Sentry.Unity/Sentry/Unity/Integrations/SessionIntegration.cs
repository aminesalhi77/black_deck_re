namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class SessionIntegration : ISdkIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public SentryOptions options; //Field offset: 0x10
		[Nullable(0)]
		public IHub hub; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal void <Register>b__0() { }

		internal void <Register>b__1() { }

	}

	private readonly SentryMonoBehaviour _sentryMonoBehaviour; //Field offset: 0x10

	public SessionIntegration(SentryMonoBehaviour sentryMonoBehaviour) { }

	public override void Register(IHub hub, SentryOptions options) { }

}

