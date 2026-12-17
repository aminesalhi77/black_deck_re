namespace Sentry.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class UnobservedTaskExceptionIntegration : ISdkIntegration
{
	private readonly IAppDomain _appDomain; //Field offset: 0x10
	private IHub _hub; //Field offset: 0x18

	[NullableContext(2)]
	internal UnobservedTaskExceptionIntegration(IAppDomain appDomain = null) { }

	[HandleProcessCorruptedStateExceptions]
	internal void Handle(object sender, UnobservedTaskExceptionEventArgs e) { }

	public override void Register(IHub hub, SentryOptions _) { }

}

