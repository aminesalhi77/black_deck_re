namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodDebugInformationTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isDocumentRefSmall; //Field offset: 0x4
	private readonly bool _isBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _sequencePointsOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal MethodDebugInformationTableReader(int numberOfRows, int documentRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	internal DocumentHandle GetDocument(MethodDebugInformationHandle handle) { }

	internal BlobHandle GetSequencePoints(MethodDebugInformationHandle handle) { }

}

