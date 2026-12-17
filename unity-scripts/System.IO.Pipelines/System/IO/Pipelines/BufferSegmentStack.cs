using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.IO.Pipelines;

internal struct BufferSegmentStack(int size)
{
	private readonly struct SegmentAsValueType
	{
		private readonly BufferSegment _value = null;

		private SegmentAsValueType(BufferSegment value)
		{
		}

		public static implicit operator SegmentAsValueType(BufferSegment s)
		{
			return default;
		}

		public static implicit operator BufferSegment(SegmentAsValueType s)
		{
			return null;
		}
	}

	private SegmentAsValueType[] _array = null;

	private int _size = 0;

	public int Count => 0;

	public bool TryPop([NotNullWhen(true)] out BufferSegment? result)
	{
		result = null;
		return false;
	}

	public void Push(BufferSegment item)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PushWithResize(BufferSegment item)
	{
	}
}
