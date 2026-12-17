namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ImportScopeTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isImportScopeRefSizeSmall; //Field offset: 0x4
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _importsOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal ImportScopeTableReader(int numberOfRows, int importScopeRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

