namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct LocalVariableTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly int _attributesOffset; //Field offset: 0x8
	private readonly int _indexOffset; //Field offset: 0xC
	private readonly int _nameOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal LocalVariableTableReader(int numberOfRows, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

