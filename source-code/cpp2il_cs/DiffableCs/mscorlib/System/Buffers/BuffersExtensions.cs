namespace System.Buffers;

[Extension]
public static class BuffersExtensions
{

	[Extension]
	public static void CopyTo(in ReadOnlySequence<T>& source, Span<T> destination) { }

	private static void CopyToMultiSegment(in ReadOnlySequence<T>& sequence, Span<T> destination) { }

	[Extension]
	public static T[] ToArray(in ReadOnlySequence<T>& sequence) { }

	[Extension]
	public static void Write(IBufferWriter<T> writer, ReadOnlySpan<T> value) { }

	private static void WriteMultiSegment(IBufferWriter<T> writer, in ReadOnlySpan<T>& source, Span<T> destination) { }

}

