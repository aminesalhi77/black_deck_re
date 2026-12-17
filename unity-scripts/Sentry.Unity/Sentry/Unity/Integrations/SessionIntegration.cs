using Sentry.Integrations;

namespace Sentry.Unity.Integrations;

internal class SessionIntegration : ISdkIntegration
{
	private readonly SentryMonoBehaviour _sentryMonoBehaviour;

	public SessionIntegration(SentryMonoBehaviour sentryMonoBehaviour)
	{
	}

	public void Register(IHub hub, SentryOptions options)
	{
	}
}
