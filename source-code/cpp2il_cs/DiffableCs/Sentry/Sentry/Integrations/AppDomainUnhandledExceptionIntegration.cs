namespace Sentry.Integrations;

[Nullable(0)]
[NullableContext(1)]
internal class AppDomainUnhandledExceptionIntegration : ISdkIntegration
{
	private readonly IAppDomain _appDomain; //Field offset: 0x10
	[Nullable(2)]
	private IHub _hub; //Field offset: 0x18
	[Nullable(2)]
	private SentryOptions _options; //Field offset: 0x20

	[NullableContext(2)]
	internal AppDomainUnhandledExceptionIntegration(IAppDomain appDomain = null) { }

	[HandleProcessCorruptedStateExceptions]
	internal void Handle(object sender, UnhandledExceptionEventArgs e) { }

	public override void Register(IHub hub, SentryOptions options) { }

}

