using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.IO.Pipelines;

internal static class ThrowHelper
{
	[DoesNotReturn]
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(ExceptionArgument argument)
	{
		return null;
	}

	[DoesNotReturn]
	internal static void ThrowArgumentNullException(ExceptionArgument argument)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ArgumentNullException CreateArgumentNullException(ExceptionArgument argument)
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_AlreadyReading()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_AlreadyReading()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoReadToComplete()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_NoReadToComplete()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_NoConcurrentOperation()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_GetResultNotCompleted()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_GetResultNotCompleted()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoWritingAllowed()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_NoWritingAllowed()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoReadingAllowed()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_NoReadingAllowed()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidExaminedPosition()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_InvalidExaminedPosition()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidExaminedOrConsumedPosition()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_InvalidExaminedOrConsumedPosition()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_AdvanceToInvalidCursor()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_AdvanceToInvalidCursor()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowOperationCanceledException_ReadCanceled()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static OperationCanceledException CreateOperationCanceledException_ReadCanceled()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowOperationCanceledException_FlushCanceled()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static OperationCanceledException CreateOperationCanceledException_FlushCanceled()
	{
		return null;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidZeroByteRead()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException CreateInvalidOperationException_InvalidZeroByteRead()
	{
		return null;
	}
}
