namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct LocalConstantTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _signatureOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal LocalConstantTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

