namespace Sentry.Unity;

public abstract class SentryRuntimeOptionsConfiguration : ScriptableObject
{

	protected SentryRuntimeOptionsConfiguration() { }

	[NullableContext(1)]
	public abstract void Configure(SentryUnityOptions options) { }

}

