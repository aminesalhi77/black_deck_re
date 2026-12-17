namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct StateMachineMethodTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _isMethodRefSizeSmall; //Field offset: 0x4
	private readonly int _kickoffMethodOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal StateMachineMethodTableReader(int numberOfRows, bool declaredSorted, int methodRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

