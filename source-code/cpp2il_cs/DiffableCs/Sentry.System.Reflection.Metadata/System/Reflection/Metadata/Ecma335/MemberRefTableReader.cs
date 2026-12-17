namespace System.Reflection.Metadata.Ecma335;

internal struct MemberRefTableReader
{
	internal int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsMemberRefParentRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x5
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x6
	private readonly int _ClassOffset; //Field offset: 0x8
	private readonly int _NameOffset; //Field offset: 0xC
	private readonly int _SignatureOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal MemoryBlock Block; //Field offset: 0x18

	internal MemberRefTableReader(int numberOfRows, int memberRefParentRefSize, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

