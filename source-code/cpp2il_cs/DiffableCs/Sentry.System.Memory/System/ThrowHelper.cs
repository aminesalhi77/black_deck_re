namespace System;

internal static class ThrowHelper
{

	private static Exception CreateArgumentException_DestinationTooShort() { }

	private static Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(Type type) { }

	private static Exception CreateArgumentNullException(ExceptionArgument argument) { }

	private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument) { }

	private static Exception CreateArgumentOutOfRangeException() { }

	private static Exception CreateArgumentOutOfRangeException_PositionOutOfRange() { }

	private static Exception CreateArgumentOutOfRangeException_PrecisionTooLarge() { }

	private static Exception CreateArgumentOutOfRangeException_SymbolDoesNotFit() { }

	private static Exception CreateArrayTypeMismatchException() { }

	private static Exception CreateFormatException_BadFormatSpecifier() { }

	private static Exception CreateIndexOutOfRangeException() { }

	private static Exception CreateInvalidOperationException_EndPositionNotReached() { }

	private static Exception CreateStartOrEndArgumentValidationException(long start) { }

	internal static void ThrowArgumentException_DestinationTooShort() { }

	internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(Type type) { }

	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	internal static void ThrowArgumentOutOfRangeException() { }

	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

	internal static void ThrowArgumentOutOfRangeException_PositionOutOfRange() { }

	internal static void ThrowArgumentOutOfRangeException_PrecisionTooLarge() { }

	internal static void ThrowArgumentOutOfRangeException_SymbolDoesNotFit() { }

	internal static void ThrowArrayTypeMismatchException() { }

	internal static void ThrowFormatException_BadFormatSpecifier() { }

	internal static void ThrowIndexOutOfRangeException() { }

	internal static void ThrowInvalidOperationException_EndPositionNotReached() { }

	public static void ThrowStartOrEndArgumentValidationException(long start) { }

	public static bool TryFormatThrowFormatException(out int bytesWritten) { }

	public static bool TryParseThrowFormatException(out T value, out int bytesConsumed) { }

}

