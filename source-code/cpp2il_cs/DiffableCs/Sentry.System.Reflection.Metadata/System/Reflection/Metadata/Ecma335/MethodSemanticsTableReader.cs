namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodSemanticsTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsMethodTableRowRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsHasSemanticRefSizeSmall; //Field offset: 0x5
	private readonly int _SemanticsFlagOffset; //Field offset: 0x8
	private readonly int _MethodOffset; //Field offset: 0xC
	private readonly int _AssociationOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal MethodSemanticsTableReader(int numberOfRows, bool declaredSorted, int methodTableRowRefSize, int hasSemanticRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

