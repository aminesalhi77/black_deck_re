namespace System.Reflection.PortableExecutable;

internal sealed class PEHeader
{
	[CompilerGenerated]
	private readonly PEMagic <Magic>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly byte <MajorLinkerVersion>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private readonly byte <MinorLinkerVersion>k__BackingField; //Field offset: 0x13
	[CompilerGenerated]
	private readonly int <SizeOfCode>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <SizeOfInitializedData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <SizeOfUninitializedData>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <AddressOfEntryPoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <BaseOfCode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <BaseOfData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ulong <ImageBase>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <SectionAlignment>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <FileAlignment>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly ushort <MajorOperatingSystemVersion>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ushort <MinorOperatingSystemVersion>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private readonly ushort <MajorImageVersion>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly ushort <MinorImageVersion>k__BackingField; //Field offset: 0x46
	[CompilerGenerated]
	private readonly ushort <MajorSubsystemVersion>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ushort <MinorSubsystemVersion>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	private readonly int <SizeOfImage>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly int <SizeOfHeaders>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly uint <CheckSum>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly Subsystem <Subsystem>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly DllCharacteristics <DllCharacteristics>k__BackingField; //Field offset: 0x5A
	[CompilerGenerated]
	private readonly ulong <SizeOfStackReserve>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ulong <SizeOfStackCommit>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapReserve>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ulong <SizeOfHeapCommit>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly int <NumberOfRvaAndSizes>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly DirectoryEntry <ExportTableDirectory>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private readonly DirectoryEntry <ImportTableDirectory>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	private readonly DirectoryEntry <ResourceTableDirectory>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private readonly DirectoryEntry <ExceptionTableDirectory>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private readonly DirectoryEntry <CertificateTableDirectory>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private readonly DirectoryEntry <BaseRelocationTableDirectory>k__BackingField; //Field offset: 0xAC
	[CompilerGenerated]
	private readonly DirectoryEntry <DebugTableDirectory>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private readonly DirectoryEntry <CopyrightTableDirectory>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private readonly DirectoryEntry <GlobalPointerTableDirectory>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	private readonly DirectoryEntry <ThreadLocalStorageTableDirectory>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private readonly DirectoryEntry <LoadConfigTableDirectory>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private readonly DirectoryEntry <BoundImportTableDirectory>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private readonly DirectoryEntry <ImportAddressTableDirectory>k__BackingField; //Field offset: 0xE4
	[CompilerGenerated]
	private readonly DirectoryEntry <DelayImportTableDirectory>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private readonly DirectoryEntry <CorHeaderTableDirectory>k__BackingField; //Field offset: 0xF4

	public DirectoryEntry CorHeaderTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DirectoryEntry DebugTableDirectory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int SizeOfImage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal PEHeader(ref PEBinaryReader reader) { }

	[CompilerGenerated]
	public DirectoryEntry get_CorHeaderTableDirectory() { }

	[CompilerGenerated]
	public DirectoryEntry get_DebugTableDirectory() { }

	[CompilerGenerated]
	public int get_SizeOfImage() { }

}

