namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class SRDebugApiUtil
{

	public static string ParseErrorException(WebException ex) { }

	public static string ParseErrorResponse(string response, string fallback = "Unexpected Response") { }

	public static bool ReadResponse(HttpWebRequest request, out string result) { }

	public static string ReadResponseStream(WebResponse stream) { }

}

