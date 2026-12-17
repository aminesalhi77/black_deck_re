namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct DebugDirectoryEntry
{
	[CompilerGenerated]
	private readonly uint <Stamp>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ushort <MajorVersion>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly ushort <MinorVersion>k__BackingField; //Field offset: 0x6
	[CompilerGenerated]
	private readonly DebugDirectoryEntryType <Type>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <DataSize>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly int <DataRelativeVirtualAddress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <DataPointer>k__BackingField; //Field offset: 0x14

	public int DataPointer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int DataRelativeVirtualAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int DataSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsPortableCodeView
	{
		 get { } //Length: 20
	}

	public ushort MinorVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public uint Stamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebugDirectoryEntryType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DebugDirectoryEntry(uint stamp, ushort majorVersion, ushort minorVersion, DebugDirectoryEntryType type, int dataSize, int dataRelativeVirtualAddress, int dataPointer) { }

	[CompilerGenerated]
	public int get_DataPointer() { }

	[CompilerGenerated]
	public int get_DataRelativeVirtualAddress() { }

	[CompilerGenerated]
	public int get_DataSize() { }

	public bool get_IsPortableCodeView() { }

	[CompilerGenerated]
	public ushort get_MinorVersion() { }

	[CompilerGenerated]
	public uint get_Stamp() { }

	[CompilerGenerated]
	public DebugDirectoryEntryType get_Type() { }

}

