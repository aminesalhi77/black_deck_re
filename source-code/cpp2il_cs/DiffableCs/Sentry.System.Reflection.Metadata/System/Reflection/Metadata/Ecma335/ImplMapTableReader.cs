namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ImplMapTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsModuleRefTableRowRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsMemberForwardRowRefSizeSmall; //Field offset: 0x5
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x6
	private readonly int _FlagsOffset; //Field offset: 0x8
	private readonly int _MemberForwardedOffset; //Field offset: 0xC
	private readonly int _ImportNameOffset; //Field offset: 0x10
	private readonly int _ImportScopeOffset; //Field offset: 0x14
	internal readonly int RowSize; //Field offset: 0x18
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal ImplMapTableReader(int numberOfRows, bool declaredSorted, int moduleRefTableRowRefSize, int memberForwardedRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

	private bool CheckSorted() { }

}

