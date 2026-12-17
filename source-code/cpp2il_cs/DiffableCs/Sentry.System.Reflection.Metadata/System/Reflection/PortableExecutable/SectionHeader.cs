namespace System.Reflection.PortableExecutable;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct SectionHeader
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <VirtualSize>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <VirtualAddress>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly int <SizeOfRawData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <PointerToRawData>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PointerToRelocations>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <PointerToLineNumbers>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly ushort <NumberOfRelocations>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ushort <NumberOfLineNumbers>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	private readonly SectionCharacteristics <SectionCharacteristics>k__BackingField; //Field offset: 0x24

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int PointerToRawData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SizeOfRawData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int VirtualAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int VirtualSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal SectionHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public int get_PointerToRawData() { }

	[CompilerGenerated]
	public int get_SizeOfRawData() { }

	[CompilerGenerated]
	public int get_VirtualAddress() { }

	[CompilerGenerated]
	public int get_VirtualSize() { }

}

