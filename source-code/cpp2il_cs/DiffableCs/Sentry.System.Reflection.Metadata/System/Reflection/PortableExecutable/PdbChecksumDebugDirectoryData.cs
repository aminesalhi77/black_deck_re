namespace System.Reflection.PortableExecutable;

[IsReadOnly]
internal struct PdbChecksumDebugDirectoryData
{
	[CompilerGenerated]
	private readonly string <AlgorithmName>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ImmutableArray<Byte> <Checksum>k__BackingField; //Field offset: 0x8

	[Nullable(1)]
	public string AlgorithmName
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public ImmutableArray<Byte> Checksum
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal PdbChecksumDebugDirectoryData(string algorithmName, ImmutableArray<Byte> checksum) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_AlgorithmName() { }

	[CompilerGenerated]
	public ImmutableArray<Byte> get_Checksum() { }

}

