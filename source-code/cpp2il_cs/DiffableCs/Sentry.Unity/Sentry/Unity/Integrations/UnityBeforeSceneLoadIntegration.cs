namespace Sentry.Unity.Integrations;

internal sealed class UnityBeforeSceneLoadIntegration : ISdkIntegration
{
	[Nullable(1)]
	private readonly IApplication _application; //Field offset: 0x10

	[NullableContext(2)]
	public UnityBeforeSceneLoadIntegration(IApplication application = null) { }

	[NullableContext(1)]
	public override void Register(IHub hub, SentryOptions options) { }

}

