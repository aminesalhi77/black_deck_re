using System.Collections;

namespace System.Net;

internal abstract class WebProxyDataBuilder
{
	private const char addressListDelimiter = ';';

	private const char addressListSchemeValueDelimiter = '=';

	private const char bypassListDelimiter = ';';

	private WebProxyData m_Result;

	private const string regexReserved = "#$()+.?[\\^{|";

	public WebProxyData Build()
	{
		return null;
	}

	protected abstract void BuildInternal();

	protected void SetProxyAndBypassList(string addressString, string bypassListString)
	{
	}

	protected void SetAutoProxyUrl(string autoConfigUrl)
	{
	}

	protected void SetAutoDetectSettings(bool value)
	{
	}

	private static Uri ParseProxyUri(string proxyString)
	{
		return null;
	}

	private static Hashtable ParseProtocolProxies(string proxyListString)
	{
		return null;
	}

	private static FormatException CreateInvalidProxyStringException(string originalProxyString)
	{
		return null;
	}

	private static string BypassStringEscape(string rawString)
	{
		return null;
	}

	private static string ConvertRegexReservedChars(string rawString)
	{
		return null;
	}

	private static ArrayList ParseBypassList(string bypassListString, out bool bypassOnLocal)
	{
		bypassOnLocal = default;
		return null;
	}
}
