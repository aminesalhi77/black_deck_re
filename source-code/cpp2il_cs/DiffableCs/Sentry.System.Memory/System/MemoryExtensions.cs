namespace System;

[Extension]
internal static class MemoryExtensions
{
	internal static readonly IntPtr StringAdjustment; //Field offset: 0x0

	private static MemoryExtensions() { }

	[Extension]
	public static ReadOnlyMemory<Char> AsMemory(string text, int start, int length) { }

	[Extension]
	public static Memory<T> AsMemory(ArraySegment<T> segment) { }

	[Extension]
	public static Memory<T> AsMemory(T[] array, int start, int length) { }

	[Extension]
	public static Memory<T> AsMemory(T[] array, int start) { }

	[Extension]
	public static Span<T> AsSpan(T[] array, int start, int length) { }

	[Extension]
	public static Span<T> AsSpan(ArraySegment<T> segment) { }

	[Extension]
	public static Span<T> AsSpan(T[] array, int start) { }

	[Extension]
	public static ReadOnlySpan<Char> AsSpan(string text) { }

	[Extension]
	public static void CopyTo(T[] source, Span<T> destination) { }

	[Extension]
	public static int IndexOf(ReadOnlySpan<T> span, T value) { }

	[Extension]
	public static int IndexOf(Span<T> span, T value) { }

	[Extension]
	public static int IndexOfAny(ReadOnlySpan<T> span, T value0, T value1, T value2) { }

	private static bool IsTypeComparableAsBytes(out NUInt size) { }

	private static IntPtr MeasureStringAdjustment() { }

	[Extension]
	public static bool SequenceEqual(Span<T> span, ReadOnlySpan<T> other) { }

	[Extension]
	public static bool SequenceEqual(ReadOnlySpan<T> span, ReadOnlySpan<T> other) { }

	[Extension]
	public static bool StartsWith(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }

}

