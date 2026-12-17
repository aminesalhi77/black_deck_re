using System.Runtime.CompilerServices;

namespace System;

internal static class ThrowHelper
{
	internal static void ThrowArgumentNullException(System.ExceptionArgument argument)
	{
	}

	internal static void ThrowArgumentOutOfRangeException(System.ExceptionArgument argument)
	{
	}

	private static ArgumentNullException GetArgumentNullException(System.ExceptionArgument argument)
	{
		return null;
	}

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(System.ExceptionArgument argument)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetArgumentName(System.ExceptionArgument argument)
	{
		return null;
	}
}
