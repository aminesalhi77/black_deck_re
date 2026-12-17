namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct StandAloneSigTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x4
	private readonly int _SignatureOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal StandAloneSigTableReader(int numberOfRows, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

