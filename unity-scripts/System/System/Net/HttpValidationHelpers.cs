namespace System.Net;

internal static class HttpValidationHelpers
{
	private static readonly char[] s_httpTrimCharacters;

	internal static string CheckBadHeaderNameChars(string name)
	{
		return null;
	}

	internal static bool ContainsNonAsciiChars(string token)
	{
		return false;
	}

	internal static bool IsValidToken(string token)
	{
		return false;
	}

	public static string CheckBadHeaderValueChars(string value)
	{
		return null;
	}

	public static bool IsInvalidMethodOrHeaderString(string stringValue)
	{
		return false;
	}
}
