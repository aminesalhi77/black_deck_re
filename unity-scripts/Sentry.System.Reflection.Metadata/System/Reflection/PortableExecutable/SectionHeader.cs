namespace System.Reflection.PortableExecutable;

internal readonly struct SectionHeader
{
	private readonly int PointerToRelocations = 0;

	private readonly int PointerToLineNumbers = 0;

	private readonly ushort NumberOfRelocations = 0;

	private readonly ushort NumberOfLineNumbers = 0;

	private readonly SectionCharacteristics SectionCharacteristics = SectionCharacteristics.TypeReg;

	public string Name { get; } = null;

	public int VirtualSize { get; } = 0;

	public int VirtualAddress { get; } = 0;

	public int SizeOfRawData { get; } = 0;

	public int PointerToRawData { get; } = 0;

	internal SectionHeader(ref PEBinaryReader reader)
	{
	}
}
