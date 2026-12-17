namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodPtrTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsMethodTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _MethodOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal MethodPtrTableReader(int numberOfRows, int methodTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

