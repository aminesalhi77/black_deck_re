namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct EnCLogTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly int _TokenOffset; //Field offset: 0x4
	private readonly int _FuncCodeOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal EnCLogTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset, MetadataStreamKind metadataStreamKind) { }

}

