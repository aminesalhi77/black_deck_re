namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct ExportedTypeTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsImplementationRefSizeSmall; //Field offset: 0x4
	private readonly bool _IsStringHeapRefSizeSmall; //Field offset: 0x5
	private readonly int _FlagsOffset; //Field offset: 0x8
	private readonly int _TypeDefIdOffset; //Field offset: 0xC
	private readonly int _TypeNameOffset; //Field offset: 0x10
	private readonly int _TypeNamespaceOffset; //Field offset: 0x14
	private readonly int _ImplementationOffset; //Field offset: 0x18
	internal readonly int RowSize; //Field offset: 0x1C
	internal readonly MemoryBlock Block; //Field offset: 0x20

	internal ExportedTypeTableReader(int numberOfRows, int implementationRefSize, int stringHeapRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

