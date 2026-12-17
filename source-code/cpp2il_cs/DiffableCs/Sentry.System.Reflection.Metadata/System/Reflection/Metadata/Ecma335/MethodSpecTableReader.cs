namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodSpecTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsMethodDefOrRefRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _MethodOffset; //Field offset: 0x8
	private readonly int _InstantiationOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal MethodSpecTableReader(int numberOfRows, int methodDefOrRefRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

