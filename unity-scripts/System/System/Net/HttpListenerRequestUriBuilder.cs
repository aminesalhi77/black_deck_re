using System.Collections.Generic;
using System.Text;

namespace System.Net;

internal sealed class HttpListenerRequestUriBuilder
{
	private enum ParsingResult
	{
		Success = 0,
		InvalidString = 1,
		EncodingError = 2
	}

	private enum EncodingType
	{
		Primary = 0,
		Secondary = 1
	}

	private static readonly bool useCookedRequestUrl;

	private static readonly Encoding utf8Encoding;

	private static readonly Encoding ansiEncoding;

	private readonly string rawUri;

	private readonly string cookedUriScheme;

	private readonly string cookedUriHost;

	private readonly string cookedUriPath;

	private readonly string cookedUriQuery;

	private StringBuilder requestUriString;

	private List<byte> rawOctets;

	private string rawPath;

	private Uri requestUri;

	static HttpListenerRequestUriBuilder()
	{
	}

	private HttpListenerRequestUriBuilder(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery)
	{
	}

	public static Uri GetRequestUri(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery)
	{
		return null;
	}

	private Uri Build()
	{
		return null;
	}

	private void BuildRequestUriUsingCookedPath()
	{
	}

	private void BuildRequestUriUsingRawPath()
	{
	}

	private static Encoding GetEncoding(EncodingType type)
	{
		return null;
	}

	private ParsingResult BuildRequestUriUsingRawPath(Encoding encoding)
	{
		return ParsingResult.Success;
	}

	private ParsingResult ParseRawPath(Encoding encoding)
	{
		return ParsingResult.Success;
	}

	private bool AppendUnicodeCodePointValuePercentEncoded(string codePoint)
	{
		return false;
	}

	private bool AddPercentEncodedOctetToRawOctetsList(Encoding encoding, string escapedCharacter)
	{
		return false;
	}

	private bool EmptyDecodeAndAppendRawOctetsList(Encoding encoding)
	{
		return false;
	}

	private static void AppendOctetsPercentEncoded(StringBuilder target, IEnumerable<byte> octets)
	{
	}

	private static string GetOctetsAsString(IEnumerable<byte> octets)
	{
		return null;
	}

	private static string GetPath(string uriString)
	{
		return null;
	}

	private static string AddSlashToAsteriskOnlyPath(string path)
	{
		return null;
	}

	private void LogWarning(string methodName, string message, params object[] args)
	{
	}
}
