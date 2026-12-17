using System.Collections.Immutable;
using System.IO;
using System.Reflection.Internal;
using System.Reflection.Metadata;

namespace System.Reflection.PortableExecutable;

internal sealed class PEReader : IDisposable
{
	private MemoryBlockProvider _peImage;

	private PEHeaders _lazyPEHeaders;

	private AbstractMemoryBlock _lazyMetadataBlock;

	private AbstractMemoryBlock _lazyImageBlock;

	private AbstractMemoryBlock[] _lazyPESectionBlocks;

	public bool IsLoadedImage { get; }

	public PEHeaders PEHeaders => null;

	public PEReader(Stream peStream)
	{
	}

	public PEReader(Stream peStream, PEStreamOptions options)
	{
	}

	public PEReader(Stream peStream, PEStreamOptions options, int size)
	{
	}

	public void Dispose()
	{
	}

	private MemoryBlockProvider GetPEImage()
	{
		return null;
	}

	private void InitializePEHeaders()
	{
	}

	private static PEHeaders ReadPEHeadersNoLock(Stream stream, long imageStartPosition, int imageSize, bool isLoadedImage)
	{
		return null;
	}

	public ImmutableArray<DebugDirectoryEntry> ReadDebugDirectory()
	{
		return default;
	}

	internal static ImmutableArray<DebugDirectoryEntry> ReadDebugDirectoryEntries(BlobReader reader)
	{
		return default;
	}

	private AbstractMemoryBlock GetDebugDirectoryEntryDataBlock(DebugDirectoryEntry entry)
	{
		return null;
	}

	public CodeViewDebugDirectoryData ReadCodeViewDebugDirectoryData(DebugDirectoryEntry entry)
	{
		return default;
	}

	internal static CodeViewDebugDirectoryData DecodeCodeViewDebugDirectoryData(AbstractMemoryBlock block)
	{
		return default;
	}

	public PdbChecksumDebugDirectoryData ReadPdbChecksumDebugDirectoryData(DebugDirectoryEntry entry)
	{
		return default;
	}

	internal static PdbChecksumDebugDirectoryData DecodePdbChecksumDebugDirectoryData(AbstractMemoryBlock block)
	{
		return default;
	}
}
