namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal struct StringHeap
{
	private static String[] s_virtualValues; //Field offset: 0x0
	internal readonly MemoryBlock Block; //Field offset: 0x0
	private VirtualHeap _lazyVirtualHeap; //Field offset: 0x10

	internal StringHeap(MemoryBlock block, MetadataKind metadataKind) { }

	internal bool EqualsRaw(StringHandle rawHandle, string asciiString) { }

	private static MemoryBlock TrimEnd(MemoryBlock block) { }

}

