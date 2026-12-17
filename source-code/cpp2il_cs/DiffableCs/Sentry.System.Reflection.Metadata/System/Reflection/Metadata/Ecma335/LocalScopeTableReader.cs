namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct LocalScopeTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isMethodRefSmall; //Field offset: 0x4
	private readonly bool _isImportScopeRefSmall; //Field offset: 0x5
	private readonly bool _isLocalConstantRefSmall; //Field offset: 0x6
	private readonly bool _isLocalVariableRefSmall; //Field offset: 0x7
	private readonly int _importScopeOffset; //Field offset: 0x8
	private readonly int _variableListOffset; //Field offset: 0xC
	private readonly int _constantListOffset; //Field offset: 0x10
	private readonly int _startOffsetOffset; //Field offset: 0x14
	private readonly int _lengthOffset; //Field offset: 0x18
	internal readonly int RowSize; //Field offset: 0x1C
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal LocalScopeTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, int importScopeRefSize, int localVariableRefSize, int localConstantRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

