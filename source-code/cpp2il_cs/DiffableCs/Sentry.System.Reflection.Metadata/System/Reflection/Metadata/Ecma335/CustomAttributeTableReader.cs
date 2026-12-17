namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct CustomAttributeTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsHasCustomAttributeRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsCustomAttributeTypeRefSizeSmall; //Field offset: 0x5
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x6
	private readonly int _ParentOffset; //Field offset: 0x8
	private readonly int _TypeOffset; //Field offset: 0xC
	private readonly int _ValueOffset; //Field offset: 0x10
	internal readonly int RowSize; //Field offset: 0x14
	internal readonly MemoryBlock Block; //Field offset: 0x18
	[Nullable(2)]
	internal readonly Int32[] PtrTable; //Field offset: 0x28

	internal CustomAttributeTableReader(int numberOfRows, bool declaredSorted, int hasCustomAttributeRefSize, int customAttributeTypeRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

