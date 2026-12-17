namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct FieldRVATableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsFieldTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _RvaOffset; //Field offset: 0x8
	private readonly int _FieldOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal FieldRVATableReader(int numberOfRows, bool declaredSorted, int fieldTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

