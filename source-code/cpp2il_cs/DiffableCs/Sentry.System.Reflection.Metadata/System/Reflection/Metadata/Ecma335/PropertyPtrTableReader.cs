namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct PropertyPtrTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsPropertyTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _PropertyOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal PropertyPtrTableReader(int numberOfRows, int propertyTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

