namespace System.Net;

internal static class ValidationHelper
{
	public static string[] EmptyArray;

	internal static readonly char[] InvalidMethodChars;

	internal static readonly char[] InvalidParamChars;

	public static string[] MakeEmptyArrayNull(string[] stringArray)
	{
		return null;
	}

	public static string MakeStringNull(string stringValue)
	{
		return null;
	}

	public static string ExceptionMessage(Exception exception)
	{
		return null;
	}

	public static string ToString(object objectValue)
	{
		return null;
	}

	public static string HashString(object objectValue)
	{
		return null;
	}

	public static bool IsInvalidHttpString(string stringValue)
	{
		return false;
	}

	public static bool IsBlankString(string stringValue)
	{
		return false;
	}

	public static bool ValidateTcpPort(int port)
	{
		return false;
	}

	public static bool ValidateRange(int actual, int fromAllowed, int toAllowed)
	{
		return false;
	}

	internal static void ValidateSegment(ArraySegment<byte> segment)
	{
	}
}
