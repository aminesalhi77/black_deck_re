namespace System.Net;

internal static class HttpValidationHelpers
{
	private static readonly Char[] s_httpTrimCharacters; //Field offset: 0x0

	private static HttpValidationHelpers() { }

	internal static string CheckBadHeaderNameChars(string name) { }

	public static string CheckBadHeaderValueChars(string value) { }

	internal static bool ContainsNonAsciiChars(string token) { }

	public static bool IsInvalidMethodOrHeaderString(string stringValue) { }

	internal static bool IsValidToken(string token) { }

}

