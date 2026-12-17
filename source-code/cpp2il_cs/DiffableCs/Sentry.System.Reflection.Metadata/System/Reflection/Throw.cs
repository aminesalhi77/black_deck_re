namespace System.Reflection;

[Nullable(0)]
[NullableContext(1)]
internal static class Throw
{

	[DoesNotReturn]
	internal static void ArgumentNull(string parameterName) { }

	[DoesNotReturn]
	internal static void ArgumentOutOfRange(string parameterName) { }

	[DoesNotReturn]
	internal static void ImageTooSmall() { }

	[DoesNotReturn]
	internal static void ImageTooSmallOrContainsInvalidOffsetOrCount() { }

	[DoesNotReturn]
	internal static void InvalidArgument(string message, string parameterName) { }

	[DoesNotReturn]
	internal static void InvalidCast() { }

	[DoesNotReturn]
	internal static void InvalidCompressedInteger() { }

	[DoesNotReturn]
	internal static void InvalidHandle() { }

	[DoesNotReturn]
	internal static void InvalidOperation_PEImageNotAvailable() { }

	[DoesNotReturn]
	internal static void InvalidToken() { }

	[DoesNotReturn]
	internal static void OutOfBounds() { }

	[DoesNotReturn]
	internal static void PEReaderDisposed() { }

	[DoesNotReturn]
	internal static void ReferenceOverflow() { }

	[DoesNotReturn]
	internal static void SequencePointValueOutOfRange() { }

	[DoesNotReturn]
	internal static void TableNotSorted(TableIndex tableIndex) { }

}

