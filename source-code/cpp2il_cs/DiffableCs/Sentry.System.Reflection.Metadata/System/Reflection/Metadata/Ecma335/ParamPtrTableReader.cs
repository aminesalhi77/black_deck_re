namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ParamPtrTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsParamTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _ParamOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal ParamPtrTableReader(int numberOfRows, int paramTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

