namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct EnCMapTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly int _TokenOffset; //Field offset: 0x4
	internal readonly int RowSize; //Field offset: 0x8
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal EnCMapTableReader(int numberOfRows, MemoryBlock containingBlock, int containingBlockOffset) { }

}

