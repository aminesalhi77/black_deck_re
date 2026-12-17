namespace Sentry.Integrations;

[NullableContext(1)]
public interface ISdkIntegration
{

	public void Register(IHub hub, SentryOptions options) { }

}

