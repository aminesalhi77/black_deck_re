using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web;

internal static class SpanUtility
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValidIndex<T>(ReadOnlySpan<T> span, int index)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsValidIndex<T>(Span<T> span, int index)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryWriteUInt64LittleEndian(Span<byte> span, int offset, ulong value)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool AreValidIndexAndLength(int spanRealLength, int requestedOffset, int requestedLength)
	{
		return false;
	}
}
