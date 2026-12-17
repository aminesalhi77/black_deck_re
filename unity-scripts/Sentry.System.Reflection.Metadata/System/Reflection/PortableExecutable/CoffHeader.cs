namespace System.Reflection.PortableExecutable;

internal sealed class CoffHeader
{
	private readonly Machine Machine;

	private readonly int PointerToSymbolTable;

	private readonly int NumberOfSymbols;

	private readonly short SizeOfOptionalHeader;

	private readonly Characteristics Characteristics;

	public short NumberOfSections { get; }

	public int TimeDateStamp { get; }

	internal CoffHeader(ref PEBinaryReader reader)
	{
	}
}
