namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct FieldMarshalTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsHasFieldMarshalRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _ParentOffset; //Field offset: 0x8
	private readonly int _NativeTypeOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal FieldMarshalTableReader(int numberOfRows, bool declaredSorted, int hasFieldMarshalRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

