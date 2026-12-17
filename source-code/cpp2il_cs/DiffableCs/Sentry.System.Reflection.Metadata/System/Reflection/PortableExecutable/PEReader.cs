namespace System.Reflection.PortableExecutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PEReader : IDisposable
{
	[CompilerGenerated]
	private readonly bool <IsLoadedImage>k__BackingField; //Field offset: 0x10
	private MemoryBlockProvider _peImage; //Field offset: 0x18
	private PEHeaders _lazyPEHeaders; //Field offset: 0x20
	private AbstractMemoryBlock _lazyMetadataBlock; //Field offset: 0x28
	private AbstractMemoryBlock _lazyImageBlock; //Field offset: 0x30
	private AbstractMemoryBlock[] _lazyPESectionBlocks; //Field offset: 0x38

	public bool IsLoadedImage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PEHeaders PEHeaders
	{
		 get { } //Length: 36
	}

	public PEReader(Stream peStream) { }

	public PEReader(Stream peStream, PEStreamOptions options) { }

	public PEReader(Stream peStream, PEStreamOptions options, int size) { }

	internal static CodeViewDebugDirectoryData DecodeCodeViewDebugDirectoryData(AbstractMemoryBlock block) { }

	internal static PdbChecksumDebugDirectoryData DecodePdbChecksumDebugDirectoryData(AbstractMemoryBlock block) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public bool get_IsLoadedImage() { }

	public PEHeaders get_PEHeaders() { }

	private AbstractMemoryBlock GetDebugDirectoryEntryDataBlock(DebugDirectoryEntry entry) { }

	private MemoryBlockProvider GetPEImage() { }

	private void InitializePEHeaders() { }

	public CodeViewDebugDirectoryData ReadCodeViewDebugDirectoryData(DebugDirectoryEntry entry) { }

	[NullableContext(0)]
	public ImmutableArray<DebugDirectoryEntry> ReadDebugDirectory() { }

	[NullableContext(0)]
	internal static ImmutableArray<DebugDirectoryEntry> ReadDebugDirectoryEntries(BlobReader reader) { }

	public PdbChecksumDebugDirectoryData ReadPdbChecksumDebugDirectoryData(DebugDirectoryEntry entry) { }

	private static PEHeaders ReadPEHeadersNoLock(Stream stream, long imageStartPosition, int imageSize, bool isLoadedImage) { }

}

