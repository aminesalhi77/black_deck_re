namespace Sentry.Integrations;

internal class AutoSessionTrackingIntegration : ISdkIntegration
{

	public AutoSessionTrackingIntegration() { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions options) { }

}

