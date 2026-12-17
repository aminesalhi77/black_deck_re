namespace System.Runtime.InteropServices;

internal static class MemoryMarshal
{

	public static ReadOnlySpan<Byte> AsBytes(ReadOnlySpan<T> span) { }

	public static Span<TTo> Cast(Span<TFrom> span) { }

	public static T GetReference(Span<T> span) { }

	public static T GetReference(ReadOnlySpan<T> span) { }

	public static T Read(ReadOnlySpan<Byte> source) { }

	public static bool TryGetArray(ReadOnlyMemory<T> memory, out ArraySegment<T>& segment) { }

	public static bool TryWrite(Span<Byte> destination, ref T value) { }

	public static void Write(Span<Byte> destination, ref T value) { }

}

