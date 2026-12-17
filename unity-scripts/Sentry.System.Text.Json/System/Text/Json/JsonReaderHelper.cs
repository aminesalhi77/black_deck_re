using System.Numerics;
using System.Runtime.CompilerServices;

namespace System.Text.Json;

internal static class JsonReaderHelper
{
	public static readonly UTF8Encoding s_utf8Encoding;

	public static (int, int) CountNewLines(ReadOnlySpan<byte> data)
	{
		return default;
	}

	internal static JsonValueKind ToValueKind(this JsonTokenType tokenType)
	{
		return JsonValueKind.Undefined;
	}

	public static bool IsTokenTypePrimitive(JsonTokenType tokenType)
	{
		return false;
	}

	public static bool IsHexDigit(byte nextByte)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int IndexOfQuoteOrAnyControlOrBackSlash(this ReadOnlySpan<byte> span)
	{
		return 0;
	}

	private static int IndexOfOrLessThan(ref byte searchSpace, byte value0, byte value1, byte lessThan, int length)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundByte(Vector<byte> match)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int LocateFirstFoundByte(ulong match)
	{
		return 0;
	}

	public static bool TryGetEscapedDateTimeOffset(ReadOnlySpan<byte> source, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	public static string GetUnescapedString(ReadOnlySpan<byte> utf8Source, int idx)
	{
		return null;
	}

	public static string TranscodeHelper(ReadOnlySpan<byte> utf8Unescaped)
	{
		return null;
	}

	internal static int GetUtf8ByteCount(ReadOnlySpan<char> text)
	{
		return 0;
	}

	internal static int GetUtf8FromText(ReadOnlySpan<char> text, Span<byte> dest)
	{
		return 0;
	}

	internal static string GetTextFromUtf8(ReadOnlySpan<byte> utf8Text)
	{
		return null;
	}

	internal static void Unescape(ReadOnlySpan<byte> source, Span<byte> destination, int idx, out int written)
	{
		written = default;
	}

	private static void EncodeToUtf8Bytes(uint scalar, Span<byte> utf8Destination, out int bytesWritten)
	{
		bytesWritten = default;
	}
}
