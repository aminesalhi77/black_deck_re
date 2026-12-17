namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct AssemblyRefTableReader
{
	internal readonly int NumberOfNonVirtualRows; //Field offset: 0x0
	internal readonly int NumberOfVirtualRows; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x8
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x9
	private readonly int _MajorVersionOffset; //Field offset: 0xC
	private readonly int _MinorVersionOffset; //Field offset: 0x10
	private readonly int _BuildNumberOffset; //Field offset: 0x14
	private readonly int _RevisionNumberOffset; //Field offset: 0x18
	private readonly int _FlagsOffset; //Field offset: 0x1C
	private readonly int _PublicKeyOrTokenOffset; //Field offset: 0x20
	private readonly int _NameOffset; //Field offset: 0x24
	private readonly int _CultureOffset; //Field offset: 0x28
	private readonly int _HashValueOffset; //Field offset: 0x2C
	internal readonly int RowSize; //Field offset: 0x30
	internal readonly MemoryBlock Block; //Field offset: 0x38

	internal AssemblyRefTableReader(int numberOfRows, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset, MetadataKind metadataKind) { }

	internal StringHandle GetName(int rowId) { }

}

