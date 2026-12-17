namespace System.Globalization;

public static class CharUnicodeInfo
{

	private static ReadOnlySpan<Byte> CategoriesValue
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> CategoryLevel1Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> CategoryLevel2Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> CategoryLevel3Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> NumericLevel1Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> NumericLevel2Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> NumericLevel3Index
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> NumericValues
	{
		private get { } //Length: 80
	}

	private static ReadOnlySpan<Byte> get_CategoriesValue() { }

	private static ReadOnlySpan<Byte> get_CategoryLevel1Index() { }

	private static ReadOnlySpan<Byte> get_CategoryLevel2Index() { }

	private static ReadOnlySpan<Byte> get_CategoryLevel3Index() { }

	private static ReadOnlySpan<Byte> get_NumericLevel1Index() { }

	private static ReadOnlySpan<Byte> get_NumericLevel2Index() { }

	private static ReadOnlySpan<Byte> get_NumericLevel3Index() { }

	private static ReadOnlySpan<Byte> get_NumericValues() { }

	public static double GetNumericValue(char ch) { }

	public static UnicodeCategory GetUnicodeCategory(char ch) { }

	public static UnicodeCategory GetUnicodeCategory(string s, int index) { }

	public static UnicodeCategory GetUnicodeCategory(int codePoint) { }

	internal static int InternalConvertToUtf32(string s, int index) { }

	internal static int InternalConvertToUtf32(string s, int index, out int charLength) { }

	internal static byte InternalGetCategoryValue(int ch, int offset) { }

	internal static double InternalGetNumericValue(int ch) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index) { }

	internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength) { }

	internal static bool IsWhiteSpace(string s, int index) { }

	internal static bool IsWhiteSpace(char c) { }

}

