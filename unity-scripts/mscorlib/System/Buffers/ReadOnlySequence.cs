using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Buffers;

[DebuggerTypeProxy(typeof(ReadOnlySequenceDebugView<>))]
[DebuggerDisplay("{ToString(),raw}")]
public readonly struct ReadOnlySequence<T>
{
	public struct Enumerator(in ReadOnlySequence<T> sequence)
	{
		private readonly ReadOnlySequence<T> _sequence = default;

		private SequencePosition _next = default;

		private ReadOnlyMemory<T> _currentMemory = default;

		public ReadOnlyMemory<T> Current => default;

		public bool MoveNext()
		{
			return false;
		}
	}

	private enum SequenceType
	{
		MultiSegment = 0,
		Array = 1,
		MemoryManager = 2,
		String = 3,
		Empty = 4
	}

	private readonly object _startObject = null;

	private readonly object _endObject = null;

	private readonly int _startInteger = 0;

	private readonly int _endInteger = 0;

	public static readonly ReadOnlySequence<T> Empty;

	public long Length => 0L;

	public bool IsSingleSegment
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return false;
		}
	}

	public ReadOnlyMemory<T> First => default;

	public SequencePosition Start
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	public SequencePosition End
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ReadOnlySequence(object startSegment, int startIndexAndFlags, object endSegment, int endIndexAndFlags)
	{
	}

	public ReadOnlySequence(ReadOnlySequenceSegment<T> startSegment, int startIndex, ReadOnlySequenceSegment<T> endSegment, int endIndex)
	{
	}

	public ReadOnlySequence(T[] array)
	{
	}

	public ReadOnlySequence(T[] array, int start, int length)
	{
	}

	public ReadOnlySequence<T> Slice(long start, long length)
	{
		return default;
	}

	public ReadOnlySequence<T> Slice(int start, int length)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	public bool TryGet(ref SequencePosition position, out ReadOnlyMemory<T> memory, bool advance = true)
	{
		memory = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool TryGetBuffer(in SequencePosition position, out ReadOnlyMemory<T> memory, out SequencePosition next)
	{
		memory = default;
		next = default;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ReadOnlyMemory<T> GetFirstBuffer()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ReadOnlyMemory<T> GetFirstBufferSlow(object startObject, bool isMultiSegment)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static SequencePosition SeekMultiSegment(ReadOnlySequenceSegment<T> currentSegment, object endObject, int endIndex, long offset, ExceptionArgument argument)
	{
		return default;
	}

	private static SequencePosition GetEndPosition(ReadOnlySequenceSegment<T> startSegment, object startObject, int startIndex, object endObject, int endIndex, long length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private SequenceType GetSequenceType()
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int GetIndex(in SequencePosition position)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int GetIndex(int Integer)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private ReadOnlySequence<T> SliceImpl(in SequencePosition start, in SequencePosition end)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private long GetLength()
	{
		return 0L;
	}

	internal bool TryGetString(out string text, out int start, out int length)
	{
		text = null;
		start = default;
		length = default;
		return false;
	}
}
internal static class ReadOnlySequence
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int SegmentToSequenceStart(int startIndex)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int SegmentToSequenceEnd(int endIndex)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int ArrayToSequenceStart(int startIndex)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int ArrayToSequenceEnd(int endIndex)
	{
		return 0;
	}
}
