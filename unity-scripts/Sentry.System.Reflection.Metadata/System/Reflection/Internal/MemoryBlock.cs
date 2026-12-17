using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.Internal;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal readonly struct MemoryBlock
{
	internal unsafe readonly byte* Pointer = null;

	internal readonly int Length = 0;

	internal unsafe MemoryBlock(byte* buffer, int length)
	{
	}

	internal unsafe static MemoryBlock CreateChecked(byte* buffer, int length)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void CheckBounds(int offset, int byteCount)
	{
	}

	internal MemoryBlock GetMemoryBlockAt(int offset, int length)
	{
		return default;
	}

	internal byte PeekByte(int offset)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal uint PeekUInt32(int offset)
	{
		return 0u;
	}

	internal int PeekCompressedInteger(int offset, out int numberOfBytesRead)
	{
		numberOfBytesRead = default;
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal ushort PeekUInt16(int offset)
	{
		return 0;
	}

	internal uint PeekReferenceUnchecked(int offset, bool smallRefSize)
	{
		return 0u;
	}

	internal int PeekReference(int offset, bool smallRefSize)
	{
		return 0;
	}

	internal int PeekHeapReference(int offset, bool smallRefSize)
	{
		return 0;
	}

	internal string PeekUtf8(int offset, int byteCount)
	{
		return null;
	}

	internal string PeekUtf8NullTerminated(int offset, byte[]? prefix, MetadataStringDecoder utf8Decoder, out int numberOfBytesRead, char terminator = '\0')
	{
		numberOfBytesRead = default;
		return null;
	}

	internal int GetUtf8NullTerminatedLength(int offset, out int numberOfBytesRead, char terminator = '\0')
	{
		numberOfBytesRead = default;
		return 0;
	}

	internal int CompareUtf8NullTerminatedStringWithAsciiString(int offset, string asciiString)
	{
		return 0;
	}

	internal byte[] PeekBytes(int offset, int byteCount)
	{
		return null;
	}

	internal bool IsOrderedByReferenceAscending(int rowSize, int referenceOffset, bool isReferenceSmall)
	{
		return false;
	}

	internal int[] BuildPtrTable(int numberOfRows, int rowSize, int referenceOffset, bool isReferenceSmall)
	{
		return null;
	}

	private void ReadColumn(uint[] result, int rowSize, int referenceOffset, bool isReferenceSmall)
	{
	}

	internal bool PeekHeapValueOffsetAndSize(int index, out int offset, out int size)
	{
		offset = default;
		size = default;
		return false;
	}
}
