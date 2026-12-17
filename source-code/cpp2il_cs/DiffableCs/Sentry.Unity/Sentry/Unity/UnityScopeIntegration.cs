namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal class UnityScopeIntegration : ISdkIntegration
{
	private readonly IApplication _application; //Field offset: 0x10

	public UnityScopeIntegration(IApplication application) { }

	public override void Register(IHub hub, SentryOptions options) { }

}

