namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ModuleRefTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly int _NameOffset; //Field offset: 0x8
	internal readonly int RowSize; //Field offset: 0xC
	internal readonly MemoryBlock Block; //Field offset: 0x10

	internal ModuleRefTableReader(int numberOfRows, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

