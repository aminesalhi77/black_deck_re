namespace System;

internal static class ThrowHelper
{

	private static string GetArgumentName(ExceptionArgument argument) { }

	private static ArgumentNullException GetArgumentNullException(ExceptionArgument argument) { }

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(ExceptionArgument argument) { }

	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

}

