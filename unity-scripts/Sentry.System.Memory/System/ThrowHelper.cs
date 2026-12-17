using System.Runtime.CompilerServices;

namespace System;

internal static class ThrowHelper
{
	internal static void ThrowArgumentNullException(System.ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentNullException(System.ExceptionArgument argument)
	{
		return null;
	}

	internal static void ThrowArrayTypeMismatchException()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArrayTypeMismatchException()
	{
		return null;
	}

	internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(Type type)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(Type type)
	{
		return null;
	}

	internal static void ThrowArgumentException_DestinationTooShort()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentException_DestinationTooShort()
	{
		return null;
	}

	internal static void ThrowIndexOutOfRangeException()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateIndexOutOfRangeException()
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException()
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException(System.ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException(System.ExceptionArgument argument)
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException_PrecisionTooLarge()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException_PrecisionTooLarge()
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException_SymbolDoesNotFit()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException_SymbolDoesNotFit()
	{
		return null;
	}

	internal static void ThrowInvalidOperationException_EndPositionNotReached()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateInvalidOperationException_EndPositionNotReached()
	{
		return null;
	}

	internal static void ThrowArgumentOutOfRangeException_PositionOutOfRange()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateArgumentOutOfRangeException_PositionOutOfRange()
	{
		return null;
	}

	internal static void ThrowFormatException_BadFormatSpecifier()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Exception CreateFormatException_BadFormatSpecifier()
	{
		return null;
	}

	public static bool TryFormatThrowFormatException(out int bytesWritten)
	{
		bytesWritten = default;
		return false;
	}

	public static bool TryParseThrowFormatException<T>(out T value, out int bytesConsumed)
	{
		value = default;
		bytesConsumed = default;
		return false;
	}

	public static void ThrowStartOrEndArgumentValidationException(long start)
	{
	}

	private static Exception CreateStartOrEndArgumentValidationException(long start)
	{
		return null;
	}
}
