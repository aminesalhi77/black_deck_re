namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ModuleTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsGUIDHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _GenerationOffset; //Field offset: 0x8
	private readonly int _NameOffset; //Field offset: 0xC
	private readonly int _MVIdOffset; //Field offset: 0x10
	private readonly int _EnCIdOffset; //Field offset: 0x14
	private readonly int _EnCBaseIdOffset; //Field offset: 0x18
	internal readonly int RowSize; //Field offset: 0x1C
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal ModuleTableReader(int numberOfRows, int stringHeapRefSize, int guidHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

