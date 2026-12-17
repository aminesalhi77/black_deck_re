using System.IO;
using System.Net.Configuration;
using System.Text;

namespace System.Net;

public static class WebUtility
{
	private class UrlDecoder
	{
		private int _bufferSize;

		private int _numChars;

		private char[] _charBuffer;

		private int _numBytes;

		private byte[] _byteBuffer;

		private Encoding _encoding;

		private void FlushBytes()
		{
		}

		internal UrlDecoder(int bufferSize, Encoding encoding)
		{
		}

		internal void AddChar(char ch)
		{
		}

		internal void AddByte(byte b)
		{
		}

		internal string GetString()
		{
			return null;
		}
	}

	private static class HtmlEntities
	{
		private static readonly long[] entities;

		private static readonly char[] entities_values;

		public static char Lookup(string entity)
		{
			return '\0';
		}

		private static long CalculateKeyValue(string s)
		{
			return 0L;
		}
	}

	private const char HIGH_SURROGATE_START = '\ud800';

	private const char LOW_SURROGATE_START = '\udc00';

	private const char LOW_SURROGATE_END = '\udfff';

	private const int UNICODE_PLANE00_END = 65535;

	private const int UNICODE_PLANE01_START = 65536;

	private const int UNICODE_PLANE16_END = 1114111;

	private const int UnicodeReplacementChar = 65533;

	private static readonly char[] _htmlEntityEndingChars;

	private static UnicodeDecodingConformance _htmlDecodeConformance;

	private static UnicodeEncodingConformance _htmlEncodeConformance;

	private static UnicodeDecodingConformance HtmlDecodeConformance => UnicodeDecodingConformance.Auto;

	private static UnicodeEncodingConformance HtmlEncodeConformance => UnicodeEncodingConformance.Auto;

	public static string HtmlEncode(string value)
	{
		return null;
	}

	public static void HtmlEncode(string value, TextWriter output)
	{
	}

	public static string HtmlDecode(string value)
	{
		return null;
	}

	public static void HtmlDecode(string value, TextWriter output)
	{
	}

	private static int IndexOfHtmlEncodingChars(string s, int startPos)
	{
		return 0;
	}

	private static byte[] UrlEncode(byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue)
	{
		return null;
	}

	private static byte[] UrlEncode(byte[] bytes, int offset, int count)
	{
		return null;
	}

	public static string UrlEncode(string value)
	{
		return null;
	}

	public static byte[] UrlEncodeToBytes(byte[] value, int offset, int count)
	{
		return null;
	}

	private static string UrlDecodeInternal(string value, Encoding encoding)
	{
		return null;
	}

	private static byte[] UrlDecodeInternal(byte[] bytes, int offset, int count)
	{
		return null;
	}

	public static string UrlDecode(string encodedValue)
	{
		return null;
	}

	public static byte[] UrlDecodeToBytes(byte[] encodedValue, int offset, int count)
	{
		return null;
	}

	private static void ConvertSmpToUtf16(uint smpChar, out char leadingSurrogate, out char trailingSurrogate)
	{
		leadingSurrogate = default;
		trailingSurrogate = default;
	}

	private unsafe static int GetNextUnicodeScalarValueFromUtf16Surrogate(ref char* pch, ref int charsRemaining)
	{
		return 0;
	}

	private static int HexToInt(char h)
	{
		return 0;
	}

	private static char IntToHex(int n)
	{
		return '\0';
	}

	private static bool IsUrlSafeChar(char ch)
	{
		return false;
	}

	private static bool ValidateUrlEncodingParameters(byte[] bytes, int offset, int count)
	{
		return false;
	}

	private static bool StringRequiresHtmlDecoding(string s)
	{
		return false;
	}
}
