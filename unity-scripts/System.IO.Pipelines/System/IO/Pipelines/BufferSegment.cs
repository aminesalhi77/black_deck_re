using System.Buffers;
using System.Runtime.CompilerServices;

namespace System.IO.Pipelines;

internal sealed class BufferSegment : ReadOnlySequenceSegment<byte>
{
	private IMemoryOwner<byte> _memoryOwner;

	private byte[] _array;

	private BufferSegment _next;

	private int _end;

	public int End
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public BufferSegment? NextSegment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Memory<byte> AvailableMemory { get; private set; }

	public int Length => 0;

	public void SetOwnedMemory(IMemoryOwner<byte> memoryOwner)
	{
	}

	public void SetOwnedMemory(byte[] arrayPoolBuffer)
	{
	}

	public void Reset()
	{
	}

	public void ResetMemory()
	{
	}

	public void SetNext(BufferSegment segment)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static long GetLength(BufferSegment startSegment, int startIndex, BufferSegment endSegment, int endIndex)
	{
		return 0L;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static long GetLength(long startPosition, BufferSegment endSegment, int endIndex)
	{
		return 0L;
	}
}
