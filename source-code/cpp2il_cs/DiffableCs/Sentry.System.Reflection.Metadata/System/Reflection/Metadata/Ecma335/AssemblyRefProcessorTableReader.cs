namespace System.Reflection.Metadata.Ecma335;

[IsReadOnly]
internal struct AssemblyRefProcessorTableReader
{
	internal readonly int NumberOfRows; //Field offset: 0x0
	private readonly bool _IsAssemblyRefTableRowSizeSmall; //Field offset: 0x4
	private readonly int _ProcessorOffset; //Field offset: 0x8
	private readonly int _AssemblyRefOffset; //Field offset: 0xC
	internal readonly int RowSize; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18

	internal AssemblyRefProcessorTableReader(int numberOfRows, int assemblyRefTableRowRefSize, MemoryBlock containingBlock, int containingBlockOffset) { }

}

