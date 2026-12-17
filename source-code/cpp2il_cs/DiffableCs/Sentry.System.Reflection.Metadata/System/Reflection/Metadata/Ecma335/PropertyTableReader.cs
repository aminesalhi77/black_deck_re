namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct PropertyTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _FlagsOffset; //Field offset: 0x8
	private readonly int _NameOffset; //Field offset: 0xC
	private readonly int _SignatureOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal PropertyTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

