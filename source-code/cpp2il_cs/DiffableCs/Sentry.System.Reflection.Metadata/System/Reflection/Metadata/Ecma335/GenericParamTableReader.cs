namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct GenericParamTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsTypeOrMethodDefRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _NumberOffset; //Field offset: 0x8
	private readonly int _FlagsOffset; //Field offset: 0xC
	private readonly int _OwnerOffset; //Field offset: 0x10
	private readonly int _NameOffset; //Field offset: 0x14
	internal readonly int RowSize; //Field offset: 0x18
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal GenericParamTableReader(int numberOfRows, bool declaredSorted, int typeOrMethodDefRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

