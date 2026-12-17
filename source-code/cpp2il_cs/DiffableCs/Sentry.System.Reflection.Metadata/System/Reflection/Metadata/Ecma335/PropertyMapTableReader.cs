namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct PropertyMapTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeDefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsPropertyRefSizeSmall; //Field offset: 0x5
	private readonly int _ParentOffset; //Field offset: 0x8
	private readonly int _PropertyListOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal PropertyMapTableReader(int numberOfRows, int typeDefTableRowRefSize, int propertyRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

