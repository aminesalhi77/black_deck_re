using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace System.Reflection;

internal static class Throw
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidCast()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidArgument(string message, string parameterName)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidToken()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void ArgumentNull(string parameterName)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void ArgumentOutOfRange(string parameterName)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void OutOfBounds()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidHandle()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidCompressedInteger()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void ImageTooSmall()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void ImageTooSmallOrContainsInvalidOffsetOrCount()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void ReferenceOverflow()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void TableNotSorted(TableIndex tableIndex)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void InvalidOperation_PEImageNotAvailable()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void SequencePointValueOutOfRange()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	internal static void PEReaderDisposed()
	{
	}
}
