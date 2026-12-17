namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct DocumentTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isGuidHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _hashAlgorithmOffset; //Field offset: 0x8
	private readonly int _hashOffset; //Field offset: 0xC
	private readonly int _languageOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal DocumentTableReader(int numberOfRows, int guidHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	internal DocumentNameBlobHandle GetName(DocumentHandle handle) { }

}

