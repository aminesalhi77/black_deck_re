namespace Cysharp.Text;

[Nullable(0)]
[NullableContext(1)]
public static class ZString
{
	private static Encoding UTF8NoBom; //Field offset: 0x0

	private static ZString() { }

	[NullableContext(0)]
	internal static void AppendChars(ref TBufferWriter sb, ReadOnlySpan<Char> chars) { }

	public static string Format(string format, T1 arg1) { }

	public static string Format(string format, T1 arg1, T2 arg2) { }

	public static string Format(string format, T1 arg1, T2 arg2, T3 arg3) { }

	public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }

	public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10) { }

}

