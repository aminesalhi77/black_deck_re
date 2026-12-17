namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public abstract class SentryCliOptionsConfiguration : ScriptableObject
{
	public static readonly string Template; //Field offset: 0x0

	private static SentryCliOptionsConfiguration() { }

	protected SentryCliOptionsConfiguration() { }

	public abstract void Configure(SentryCliOptions cliOptions) { }

	public static string GetAssetPath(string scriptName) { }

}

