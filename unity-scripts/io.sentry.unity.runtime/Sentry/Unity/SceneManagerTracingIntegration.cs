using Sentry.Extensibility;
using Sentry.Integrations;

namespace Sentry.Unity;

public class SceneManagerTracingIntegration : ISdkIntegration
{
	private static IDiagnosticLogger Logger;

	public void Register(IHub hub, SentryOptions options)
	{
	}
}
