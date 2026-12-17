namespace System.Reflection.PortableExecutable;

internal sealed class CoffHeader
{
	[CompilerGenerated]
	private readonly Machine <Machine>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly short <NumberOfSections>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly int <TimeDateStamp>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PointerToSymbolTable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <NumberOfSymbols>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly short <SizeOfOptionalHeader>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Characteristics <Characteristics>k__BackingField; //Field offset: 0x22

	public short NumberOfSections
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int TimeDateStamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal CoffHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public short get_NumberOfSections() { }

	[CompilerGenerated]
	public int get_TimeDateStamp() { }

}

