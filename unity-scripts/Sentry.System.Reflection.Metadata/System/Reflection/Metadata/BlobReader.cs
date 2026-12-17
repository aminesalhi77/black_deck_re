using System.Diagnostics;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal struct BlobReader
{
	private static readonly char[] s_nullCharArray;

	private readonly MemoryBlock _block = default;

	private unsafe readonly byte* _endPointer = null;

	private unsafe byte* _currentPointer = null;

	private static readonly uint[] s_corEncodeTokenArray;

	public int Length => 0;

	public int Offset
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int RemainingBytes => 0;

	public unsafe BlobReader(byte* buffer, int length)
	{
	}

	internal unsafe BlobReader(MemoryBlock block)
	{
	}

	public void Reset()
	{
	}

	internal bool TryAlign(byte alignment)
	{
		return false;
	}

	internal MemoryBlock GetMemoryBlockAt(int offset, int length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void CheckBounds(int offset, int byteCount)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private unsafe byte* GetCurrentPointerAndAdvance(int length)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private unsafe byte* GetCurrentPointerAndAdvance1()
	{
		return null;
	}

	public byte ReadByte()
	{
		return 0;
	}

	public short ReadInt16()
	{
		return 0;
	}

	public ushort ReadUInt16()
	{
		return 0;
	}

	public int ReadInt32()
	{
		return 0;
	}

	public uint ReadUInt32()
	{
		return 0u;
	}

	public long ReadInt64()
	{
		return 0L;
	}

	public ulong ReadUInt64()
	{
		return 0uL;
	}

	public Guid ReadGuid()
	{
		return default;
	}

	public string ReadUTF8(int byteCount)
	{
		return null;
	}

	public byte[] ReadBytes(int byteCount)
	{
		return null;
	}

	internal string ReadUtf8NullTerminated()
	{
		return null;
	}

	private int ReadCompressedIntegerOrInvalid()
	{
		return 0;
	}

	public bool TryReadCompressedInteger(out int value)
	{
		value = default;
		return false;
	}

	public int ReadCompressedInteger()
	{
		return 0;
	}

	public bool TryReadCompressedSignedInteger(out int value)
	{
		value = default;
		return false;
	}

	public int ReadCompressedSignedInteger()
	{
		return 0;
	}

	public BlobHandle ReadBlobHandle()
	{
		return default;
	}
}
