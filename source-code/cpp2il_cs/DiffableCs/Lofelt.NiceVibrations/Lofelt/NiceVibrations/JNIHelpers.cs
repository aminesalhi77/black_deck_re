namespace Lofelt.NiceVibrations;

[Nullable(0)]
[NullableContext(1)]
internal static class JNIHelpers
{
	private static jvalue[] jniArgs; //Field offset: 0x0

	private static JNIHelpers() { }

	public static void Call(AndroidJavaObject obj, IntPtr methodId, jvalue[] jniArgs) { }

	public static void Call(AndroidJavaObject obj, IntPtr methodId) { }

	public static void Call(AndroidJavaObject obj, IntPtr methodId, float arg) { }

	public static void Call(AndroidJavaObject obj, IntPtr methodId, bool arg) { }

	public static void Call(AndroidJavaObject obj, IntPtr methodId, Single[] arg) { }

	public static ReturnType Call(AndroidJavaObject obj, string methodName) { }

	private static string javaThrowableToString(IntPtr throwable) { }

}

