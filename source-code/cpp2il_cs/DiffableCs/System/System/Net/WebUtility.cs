namespace System.Net;

public static class WebUtility
{
	private static class HtmlEntities
	{
		private static readonly Int64[] entities; //Field offset: 0x0
		private static readonly Char[] entities_values; //Field offset: 0x8

		private static HtmlEntities() { }

		private static long CalculateKeyValue(string s) { }

		public static char Lookup(string entity) { }

	}

	private class UrlDecoder
	{
		private int _bufferSize; //Field offset: 0x10
		private int _numChars; //Field offset: 0x14
		private Char[] _charBuffer; //Field offset: 0x18
		private int _numBytes; //Field offset: 0x20
		private Byte[] _byteBuffer; //Field offset: 0x28
		private Encoding _encoding; //Field offset: 0x30

		internal UrlDecoder(int bufferSize, Encoding encoding) { }

		internal void AddByte(byte b) { }

		internal void AddChar(char ch) { }

		private void FlushBytes() { }

		internal string GetString() { }

	}

	private const char HIGH_SURROGATE_START = '\uD800'; //Field offset: 0x0
	private const char LOW_SURROGATE_START = '\uDC00'; //Field offset: 0x0
	private const char LOW_SURROGATE_END = '\uDFFF'; //Field offset: 0x0
	private const int UNICODE_PLANE00_END = 65535; //Field offset: 0x0
	private const int UNICODE_PLANE01_START = 65536; //Field offset: 0x0
	private const int UNICODE_PLANE16_END = 1114111; //Field offset: 0x0
	private const int UnicodeReplacementChar = 65533; //Field offset: 0x0
	private static readonly Char[] _htmlEntityEndingChars; //Field offset: 0x0
	private static UnicodeDecodingConformance _htmlDecodeConformance; //Field offset: 0x8
	private static UnicodeEncodingConformance _htmlEncodeConformance; //Field offset: 0xC

	private static UnicodeDecodingConformance HtmlDecodeConformance
	{
		private get { } //Length: 228
	}

	private static UnicodeEncodingConformance HtmlEncodeConformance
	{
		private get { } //Length: 228
	}

	private static WebUtility() { }

	private static void ConvertSmpToUtf16(uint smpChar, out char leadingSurrogate, out char trailingSurrogate) { }

	private static UnicodeDecodingConformance get_HtmlDecodeConformance() { }

	private static UnicodeEncodingConformance get_HtmlEncodeConformance() { }

	private static int GetNextUnicodeScalarValueFromUtf16Surrogate(ref Char* pch, ref int charsRemaining) { }

	private static int HexToInt(char h) { }

	public static string HtmlDecode(string value) { }

	public static void HtmlDecode(string value, TextWriter output) { }

	public static string HtmlEncode(string value) { }

	public static void HtmlEncode(string value, TextWriter output) { }

	private static int IndexOfHtmlEncodingChars(string s, int startPos) { }

	private static char IntToHex(int n) { }

	private static bool IsUrlSafeChar(char ch) { }

	private static bool StringRequiresHtmlDecoding(string s) { }

	public static string UrlDecode(string encodedValue) { }

	private static Byte[] UrlDecodeInternal(Byte[] bytes, int offset, int count) { }

	private static string UrlDecodeInternal(string value, Encoding encoding) { }

	public static Byte[] UrlDecodeToBytes(Byte[] encodedValue, int offset, int count) { }

	public static string UrlEncode(string value) { }

	private static Byte[] UrlEncode(Byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue) { }

	private static Byte[] UrlEncode(Byte[] bytes, int offset, int count) { }

	public static Byte[] UrlEncodeToBytes(Byte[] value, int offset, int count) { }

	private static bool ValidateUrlEncodingParameters(Byte[] bytes, int offset, int count) { }

}

