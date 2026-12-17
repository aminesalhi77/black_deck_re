namespace System.Text.Json;

[Extension]
internal static class JsonHelpers
{
	private struct DateTimeParseData
	{
		public int Year; //Field offset: 0x0
		public int Month; //Field offset: 0x4
		public int Day; //Field offset: 0x8
		public int Hour; //Field offset: 0xC
		public int Minute; //Field offset: 0x10
		public int Second; //Field offset: 0x14
		public int Fraction; //Field offset: 0x18
		public int OffsetHours; //Field offset: 0x1C
		public int OffsetMinutes; //Field offset: 0x20
		public byte OffsetToken; //Field offset: 0x24

		public bool OffsetNegative
		{
			 get { } //Length: 16
		}

		public bool get_OffsetNegative() { }

	}

	private static readonly Int32[] s_daysToMonth365; //Field offset: 0x0
	private static readonly Int32[] s_daysToMonth366; //Field offset: 0x8

	private static JsonHelpers() { }

	[CompilerGenerated]
	internal static bool <TryParseDateTimeOffset>g__ParseOffset|22_0(ref DateTimeParseData parseData, ReadOnlySpan<Byte> offsetData) { }

	public static Dictionary<TKey, TValue> CreateDictionaryFromCollection(IEnumerable<KeyValuePair`2<TKey, TValue>> collection, IEqualityComparer<TKey> comparer) { }

	public static Byte[] EscapeValue(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder) { }

	private static Byte[] GetEscapedPropertyNameSection(ReadOnlySpan<Byte> utf8Value, int firstEscapeIndexVal, JavaScriptEncoder encoder) { }

	public static Byte[] GetEscapedPropertyNameSection(ReadOnlySpan<Byte> utf8Value, JavaScriptEncoder encoder) { }

	private static Byte[] GetPropertyNameSection(ReadOnlySpan<Byte> utf8Value) { }

	public static bool IsDigit(byte value) { }

	public static bool IsFinite(double value) { }

	public static bool IsFinite(float value) { }

	public static bool IsInRangeInclusive(uint value, uint lowerBound, uint upperBound) { }

	public static bool IsInRangeInclusive(int value, int lowerBound, int upperBound) { }

	public static bool IsValidDateTimeOffsetParseLength(int length) { }

	[Extension]
	public static bool TryAdd(Dictionary<TKey, TValue> dictionary, in TKey key, in TValue value) { }

	private static bool TryCreateDateTime(DateTimeParseData parseData, DateTimeKind kind, out DateTime value) { }

	private static bool TryCreateDateTimeOffset(ref DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryCreateDateTimeOffset(DateTime dateTime, ref DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryCreateDateTimeOffsetInterpretingDataAsLocalTime(DateTimeParseData parseData, out DateTimeOffset value) { }

	private static bool TryGetNextTwoDigits(ReadOnlySpan<Byte> source, ref int value) { }

	public static bool TryParseAsISO(ReadOnlySpan<Byte> source, out DateTimeOffset value) { }

	private static bool TryParseDateTimeOffset(ReadOnlySpan<Byte> source, out DateTimeParseData parseData) { }

	public static string Utf8GetString(ReadOnlySpan<Byte> bytes) { }

	public static void ValidateInt32MaxArrayLength(uint length) { }

}

