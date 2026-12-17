namespace Sentry.Unity;

public abstract class SentryBuildTimeOptionsConfiguration : ScriptableObject
{

	protected SentryBuildTimeOptionsConfiguration() { }

	[NullableContext(1)]
	public abstract void Configure(SentryUnityOptions options, SentryCliOptions cliOptions) { }

}

