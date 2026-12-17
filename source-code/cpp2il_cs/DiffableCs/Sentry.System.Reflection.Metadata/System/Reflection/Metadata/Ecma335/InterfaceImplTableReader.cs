namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct InterfaceImplTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeDefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsTypeDefOrRefRefSizeSmall; //Field offset: 0x5
	private readonly int _ClassOffset; //Field offset: 0x8
	private readonly int _InterfaceOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal InterfaceImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int typeDefOrRefRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

