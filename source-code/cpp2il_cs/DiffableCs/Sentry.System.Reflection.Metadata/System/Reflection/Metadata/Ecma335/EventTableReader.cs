namespace System.Reflection.Metadata.Ecma335;

internal struct EventTableReader
{
	internal int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeDefOrRefRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _FlagsOffset; //Field offset: 0x8
	private readonly int _NameOffset; //Field offset: 0xC
	private readonly int _EventTypeOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal MemoryBlock Block; //Field offset: 0x18

	internal EventTableReader(int numberOfRows, int typeDefOrRefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

