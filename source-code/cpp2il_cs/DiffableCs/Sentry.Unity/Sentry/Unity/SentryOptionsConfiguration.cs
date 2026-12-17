namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public abstract class SentryOptionsConfiguration : ScriptableObject
{
	public static readonly string Template; //Field offset: 0x0

	private static SentryOptionsConfiguration() { }

	protected SentryOptionsConfiguration() { }

	public abstract void Configure(SentryUnityOptions options) { }

	public static string GetAssetPath(string scriptName) { }

}

