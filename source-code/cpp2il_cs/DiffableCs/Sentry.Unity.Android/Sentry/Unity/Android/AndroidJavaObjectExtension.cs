namespace Sentry.Unity.Android;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class AndroidJavaObjectExtension
{

	[Extension]
	[NullableContext(2)]
	public static void SetIfNotNull(AndroidJavaObject javaObject, string property, T value, string valueClass = null) { }

	[Extension]
	public static void SetIfNotNull(AndroidJavaObject javaObject, string property, Nullable<Int32> value) { }

	[Extension]
	public static void SetIfNotNull(AndroidJavaObject javaObject, string property, Nullable<Boolean> value) { }

}

