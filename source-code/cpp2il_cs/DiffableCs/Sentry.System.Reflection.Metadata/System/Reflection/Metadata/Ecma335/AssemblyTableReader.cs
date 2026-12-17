namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct AssemblyTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _HashAlgIdOffset; //Field offset: 0x8
	private readonly int _MajorVersionOffset; //Field offset: 0xC
	private readonly int _MinorVersionOffset; //Field offset: 0x10
	private readonly int _BuildNumberOffset; //Field offset: 0x14
	private readonly int _RevisionNumberOffset; //Field offset: 0x18
	private readonly int _FlagsOffset; //Field offset: 0x1C
	private readonly int _PublicKeyOffset; //Field offset: 0x20
	private readonly int _NameOffset; //Field offset: 0x24
	private readonly int _CultureOffset; //Field offset: 0x28
	internal readonly int RowSize; //Field offset: 0x2C
	internal readonly MemoryBlock Block; //Field offset: 0x30

	internal AssemblyTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

