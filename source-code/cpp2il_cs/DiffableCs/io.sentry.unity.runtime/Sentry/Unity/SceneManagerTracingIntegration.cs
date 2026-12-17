namespace Sentry.Unity;

public class SceneManagerTracingIntegration : ISdkIntegration
{
	[Nullable(1)]
	private static IDiagnosticLogger Logger; //Field offset: 0x0

	public SceneManagerTracingIntegration() { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions options) { }

}

