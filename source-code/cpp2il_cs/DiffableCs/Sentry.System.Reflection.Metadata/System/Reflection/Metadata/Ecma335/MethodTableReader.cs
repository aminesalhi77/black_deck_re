namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct MethodTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsParamRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x5
	private readonly bool _IsBlobHeapRefSizeSmall; //Field offset: 0x6
	private readonly int _RvaOffset; //Field offset: 0x8
	private readonly int _ImplFlagsOffset; //Field offset: 0xC
	private readonly int _FlagsOffset; //Field offset: 0x10
	private readonly int _NameOffset; //Field offset: 0x14
	private readonly int _SignatureOffset; //Field offset: 0x18
	private readonly int _ParamListOffset; //Field offset: 0x1C
	internal readonly int RowSize; //Field offset: 0x20
	internal readonly MemoryBlock Block; //Field offset: 0x28

	internal MethodTableReader(int numberOfRows, int paramRefSize, int stringHeapRefSize, int blobHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

