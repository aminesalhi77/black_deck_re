namespace System.Reflection.Metadata.Ecma335;

internal struct ClassLayoutTableReader
{
	internal int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeDefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly int _PackagingSizeOffset; //Field offset: 0x8
	private readonly int _ClassSizeOffset; //Field offset: 0xC
	private readonly int _ParentOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal MemoryBlock Block; //Field offset: 0x18

	internal ClassLayoutTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

