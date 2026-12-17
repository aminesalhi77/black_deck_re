using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;

namespace System.Text.Json;

internal static class JsonHelpers
{
	private struct DateTimeParseData
	{
		public int Year;

		public int Month;

		public int Day;

		public int Hour;

		public int Minute;

		public int Second;

		public int Fraction;

		public int OffsetHours;

		public int OffsetMinutes;

		public byte OffsetToken;

		public bool OffsetNegative => false;
	}

	private static readonly int[] s_daysToMonth365;

	private static readonly int[] s_daysToMonth366;

	public static bool TryAdd<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, in TKey key, in TValue value)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsInRangeInclusive(uint value, uint lowerBound, uint upperBound)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsInRangeInclusive(int value, int lowerBound, int upperBound)
	{
		return false;
	}

	public static bool IsDigit(byte value)
	{
		return false;
	}

	public static string Utf8GetString(ReadOnlySpan<byte> bytes)
	{
		return null;
	}

	public static Dictionary<TKey, TValue> CreateDictionaryFromCollection<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey> comparer)
	{
		return null;
	}

	public static bool IsFinite(double value)
	{
		return false;
	}

	public static bool IsFinite(float value)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void ValidateInt32MaxArrayLength(uint length)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValidDateTimeOffsetParseLength(int length)
	{
		return false;
	}

	public static bool TryParseAsISO(ReadOnlySpan<byte> source, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	private static bool TryParseDateTimeOffset(ReadOnlySpan<byte> source, out DateTimeParseData parseData)
	{
		parseData = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool TryGetNextTwoDigits(ReadOnlySpan<byte> source, ref int value)
	{
		return false;
	}

	private static bool TryCreateDateTimeOffset(DateTime dateTime, ref DateTimeParseData parseData, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	private static bool TryCreateDateTimeOffset(ref DateTimeParseData parseData, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	private static bool TryCreateDateTimeOffsetInterpretingDataAsLocalTime(DateTimeParseData parseData, out DateTimeOffset value)
	{
		value = default;
		return false;
	}

	private static bool TryCreateDateTime(DateTimeParseData parseData, DateTimeKind kind, out DateTime value)
	{
		value = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static byte[] GetEscapedPropertyNameSection(ReadOnlySpan<byte> utf8Value, JavaScriptEncoder encoder)
	{
		return null;
	}

	public static byte[] EscapeValue(ReadOnlySpan<byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder)
	{
		return null;
	}

	private static byte[] GetEscapedPropertyNameSection(ReadOnlySpan<byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder)
	{
		return null;
	}

	private static byte[] GetPropertyNameSection(ReadOnlySpan<byte> utf8Value)
	{
		return null;
	}
}
