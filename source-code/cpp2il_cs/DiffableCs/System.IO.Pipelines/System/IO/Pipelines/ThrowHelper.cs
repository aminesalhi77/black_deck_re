namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
internal static class ThrowHelper
{

	private static ArgumentNullException CreateArgumentNullException(ExceptionArgument argument) { }

	private static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(ExceptionArgument argument) { }

	public static InvalidOperationException CreateInvalidOperationException_AdvanceToInvalidCursor() { }

	public static InvalidOperationException CreateInvalidOperationException_AlreadyReading() { }

	public static InvalidOperationException CreateInvalidOperationException_GetResultNotCompleted() { }

	public static InvalidOperationException CreateInvalidOperationException_InvalidExaminedOrConsumedPosition() { }

	public static InvalidOperationException CreateInvalidOperationException_InvalidExaminedPosition() { }

	public static InvalidOperationException CreateInvalidOperationException_InvalidZeroByteRead() { }

	public static InvalidOperationException CreateInvalidOperationException_NoConcurrentOperation() { }

	public static InvalidOperationException CreateInvalidOperationException_NoReadingAllowed() { }

	public static InvalidOperationException CreateInvalidOperationException_NoReadToComplete() { }

	public static InvalidOperationException CreateInvalidOperationException_NoWritingAllowed() { }

	public static OperationCanceledException CreateOperationCanceledException_FlushCanceled() { }

	public static OperationCanceledException CreateOperationCanceledException_ReadCanceled() { }

	[DoesNotReturn]
	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	[DoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_AdvanceToInvalidCursor() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_AlreadyReading() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_GetResultNotCompleted() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidExaminedOrConsumedPosition() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidExaminedPosition() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidZeroByteRead() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoReadingAllowed() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoReadToComplete() { }

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoWritingAllowed() { }

	[DoesNotReturn]
	public static void ThrowOperationCanceledException_FlushCanceled() { }

	[DoesNotReturn]
	public static void ThrowOperationCanceledException_ReadCanceled() { }

}

