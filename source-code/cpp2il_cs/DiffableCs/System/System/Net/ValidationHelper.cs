namespace System.Net;

internal static class ValidationHelper
{
	public static String[] EmptyArray; //Field offset: 0x0
	internal static readonly Char[] InvalidMethodChars; //Field offset: 0x8
	internal static readonly Char[] InvalidParamChars; //Field offset: 0x10

	private static ValidationHelper() { }

	public static string ExceptionMessage(Exception exception) { }

	public static string HashString(object objectValue) { }

	public static bool IsBlankString(string stringValue) { }

	public static bool IsInvalidHttpString(string stringValue) { }

	public static String[] MakeEmptyArrayNull(String[] stringArray) { }

	public static string MakeStringNull(string stringValue) { }

	public static string ToString(object objectValue) { }

	public static bool ValidateRange(int actual, int fromAllowed, int toAllowed) { }

	internal static void ValidateSegment(ArraySegment<Byte> segment) { }

	public static bool ValidateTcpPort(int port) { }

}

