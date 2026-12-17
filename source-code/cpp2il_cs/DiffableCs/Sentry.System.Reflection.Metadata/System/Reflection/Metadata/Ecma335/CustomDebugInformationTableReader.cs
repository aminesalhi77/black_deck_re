namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct CustomDebugInformationTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isHasCustomDebugInformationRefSizeSmall; //Field offset: 0x4
	private readonly bool _isGuidHeapRefSizeSmall; //Field offset: 0x5
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x6
	private readonly int _kindOffset; //Field offset: 0x8
	private readonly int _valueOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal CustomDebugInformationTableReader(int numberOfRows, bool declaredSorted, int hasCustomDebugInformationRefSize, int guidHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

