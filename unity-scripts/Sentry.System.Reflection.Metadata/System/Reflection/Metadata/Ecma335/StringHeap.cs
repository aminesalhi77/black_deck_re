using System.Reflection.Internal;

namespace System.Reflection.Metadata.Ecma335;

internal struct StringHeap
{
	private static string[] s_virtualValues;

	internal readonly MemoryBlock Block = default;

	private VirtualHeap _lazyVirtualHeap = null;

	internal StringHeap(MemoryBlock block, MetadataKind metadataKind)
	{
	}

	private static MemoryBlock TrimEnd(MemoryBlock block)
	{
		return default;
	}

	internal bool EqualsRaw(StringHandle rawHandle, string asciiString)
	{
		return false;
	}
}
