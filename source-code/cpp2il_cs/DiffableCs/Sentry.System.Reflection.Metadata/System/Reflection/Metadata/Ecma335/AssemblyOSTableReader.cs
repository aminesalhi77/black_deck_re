namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct AssemblyOSTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly int _OSPlatformIdOffset; //Field offset: 0x4
	private readonly int _OSMajorVersionIdOffset; //Field offset: 0x8
	private readonly int _OSMinorVersionIdOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal AssemblyOSTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset) { }

}

