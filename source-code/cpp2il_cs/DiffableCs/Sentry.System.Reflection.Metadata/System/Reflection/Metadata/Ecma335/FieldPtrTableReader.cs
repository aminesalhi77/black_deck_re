namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct FieldPtrTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsFieldTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _FieldOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal FieldPtrTableReader(int numberOfRows, int fieldTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

