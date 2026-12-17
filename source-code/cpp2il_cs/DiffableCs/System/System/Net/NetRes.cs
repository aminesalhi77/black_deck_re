namespace System.Net;

internal class NetRes
{

	private NetRes() { }

	public static string GetWebStatusCodeString(HttpStatusCode statusCode, string statusDescription) { }

	public static string GetWebStatusCodeString(FtpStatusCode statusCode, string statusDescription) { }

	public static string GetWebStatusString(string Res, WebExceptionStatus Status) { }

	public static string GetWebStatusString(WebExceptionStatus Status) { }

}

