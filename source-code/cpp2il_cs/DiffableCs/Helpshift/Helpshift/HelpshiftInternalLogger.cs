namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftInternalLogger
{
	private static readonly string TAG; //Field offset: 0x0
	private static AndroidJavaClass hsInternalLogger; //Field offset: 0x8

	private static HelpshiftInternalLogger() { }

	public HelpshiftInternalLogger() { }

	public static void d(string message) { }

	public static void e(string message) { }

	public static void w(string message) { }

}

