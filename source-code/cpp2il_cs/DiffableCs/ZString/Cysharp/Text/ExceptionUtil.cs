namespace Cysharp.Text;

internal static class ExceptionUtil
{

	[NullableContext(1)]
	internal static void ThrowArgumentException(string paramName) { }

	internal static void ThrowFormatError() { }

	internal static void ThrowFormatException() { }

}

