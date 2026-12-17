using System.Runtime.CompilerServices;

namespace System.Buffers;

internal static class BuffersExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo<T>(this in ReadOnlySequence<T> source, Span<T> destination)
	{
	}

	private static void CopyToMultiSegment<T>(in ReadOnlySequence<T> sequence, Span<T> destination)
	{
	}

	public static T[] ToArray<T>(this in ReadOnlySequence<T> sequence)
	{
		return null;
	}
}
