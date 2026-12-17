namespace Sentry.Unity.Android;

[Extension]
public static class BreadcrumbExtensions
{

	[Extension]
	[NullableContext(1)]
	public static AndroidJavaObject ToJavaSentryLevel(BreadcrumbLevel level) { }

}

