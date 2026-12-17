namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct AssemblyRefOSTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsAssemblyRefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _OSPlatformIdOffset; //Field offset: 0x8
	private readonly int _OSMajorVersionIdOffset; //Field offset: 0xC
	private readonly int _OSMinorVersionIdOffset; //Field offset: 0x10
	private readonly int _AssemblyRefOffset; //Field offset: 0x14
	internal readonly int RowSize; //Field offset: 0x18
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal AssemblyRefOSTableReader(int numberOfRows, int assemblyRefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

