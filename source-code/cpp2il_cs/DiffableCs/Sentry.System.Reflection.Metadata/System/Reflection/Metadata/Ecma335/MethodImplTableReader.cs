namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodImplTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeDefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsMethodDefOrRefRefSizeSmall; //Field offset: 0x5
	private readonly int _ClassOffset; //Field offset: 0x8
	private readonly int _MethodBodyOffset; //Field offset: 0xC
	private readonly int _MethodDeclarationOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal MethodImplTableReader(int numberOfRows, bool declaredSorted, int typeDefTableRowRefSize, int methodDefOrRefRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

