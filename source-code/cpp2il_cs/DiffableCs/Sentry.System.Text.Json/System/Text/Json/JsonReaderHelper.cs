namespace System.Text.Json;

[Extension]
internal static class JsonReaderHelper
{
	public static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0

	private static JsonReaderHelper() { }

	public static ValueTuple<Int32, Int32> CountNewLines(ReadOnlySpan<Byte> data) { }

	private static void EncodeToUtf8Bytes(uint scalar, Span<Byte> utf8Destination, out int bytesWritten) { }

	internal static string GetTextFromUtf8(ReadOnlySpan<Byte> utf8Text) { }

	public static string GetUnescapedString(ReadOnlySpan<Byte> utf8Source, int idx) { }

	internal static int GetUtf8ByteCount(ReadOnlySpan<Char> text) { }

	internal static int GetUtf8FromText(ReadOnlySpan<Char> text, Span<Byte> dest) { }

	private static int IndexOfOrLessThan(ref byte searchSpace, byte value0, byte value1, byte lessThan, int length) { }

	[Extension]
	public static int IndexOfQuoteOrAnyControlOrBackSlash(ReadOnlySpan<Byte> span) { }

	public static bool IsHexDigit(byte nextByte) { }

	public static bool IsTokenTypePrimitive(JsonTokenType tokenType) { }

	private static int LocateFirstFoundByte(Vector<Byte> match) { }

	private static int LocateFirstFoundByte(ulong match) { }

	[Extension]
	internal static JsonValueKind ToValueKind(JsonTokenType tokenType) { }

	public static string TranscodeHelper(ReadOnlySpan<Byte> utf8Unescaped) { }

	public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<Byte> source, out DateTimeOffset value) { }

	internal static void Unescape(ReadOnlySpan<Byte> source, Span<Byte> destination, int idx, out int written) { }

}

