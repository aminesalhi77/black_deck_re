namespace System.Buffers.Text;

internal static class Utf8Parser
{
	[Flags]
	private enum ParseNumberOptions
	{
		AllowExponent = 1
	}

	private static readonly int[] s_daysToMonth365;

	private static readonly int[] s_daysToMonth366;

	public static bool TryParse(ReadOnlySpan<byte> source, out float value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	public static bool TryParse(ReadOnlySpan<byte> source, out double value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseNormalAsFloatingPoint(ReadOnlySpan<byte> source, out double value, out int bytesConsumed, char standardFormat)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseAsSpecialFloatingPoint<T>(ReadOnlySpan<byte> source, T positiveInfinity, T negativeInfinity, T nan, out T value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	public static bool TryParse(ReadOnlySpan<byte> source, out short value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	public static bool TryParse(ReadOnlySpan<byte> source, out int value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	public static bool TryParse(ReadOnlySpan<byte> source, out long value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt16D(ReadOnlySpan<byte> source, out short value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt32D(ReadOnlySpan<byte> source, out int value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt64D(ReadOnlySpan<byte> source, out long value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt16N(ReadOnlySpan<byte> source, out short value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt32N(ReadOnlySpan<byte> source, out int value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseInt64N(ReadOnlySpan<byte> source, out long value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	[CLSCompliant(false)]
	public static bool TryParse(ReadOnlySpan<byte> source, out uint value, out int bytesConsumed, char standardFormat = '\0')
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseUInt32D(ReadOnlySpan<byte> source, out uint value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseUInt32N(ReadOnlySpan<byte> source, out uint value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseUInt16X(ReadOnlySpan<byte> source, out ushort value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseUInt32X(ReadOnlySpan<byte> source, out uint value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseUInt64X(ReadOnlySpan<byte> source, out ulong value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	private static bool TryParseNumber(ReadOnlySpan<byte> source, ref NumberBuffer number, out int bytesConsumed, ParseNumberOptions options, out bool textUsedExponentNotation)
	{
		bytesConsumed = default;
		textUsedExponentNotation = default;
		return false;
	}
}
