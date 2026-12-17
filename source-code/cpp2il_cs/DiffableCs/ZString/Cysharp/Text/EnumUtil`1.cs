namespace Cysharp.Text;

internal static class EnumUtil
{
	[Nullable(1)]
	private static readonly Dictionary<T, String> names; //Field offset: 0x0
	[Nullable(1)]
	private static readonly Dictionary<T, Byte[]> utf8names; //Field offset: 0x0

	private static EnumUtil`1() { }

	public static bool TryFormatUtf16(T value, Span<Char> dest, out int written, ReadOnlySpan<Char> _) { }

	public static bool TryFormatUtf8(T value, Span<Byte> dest, out int written, StandardFormat _) { }

}

