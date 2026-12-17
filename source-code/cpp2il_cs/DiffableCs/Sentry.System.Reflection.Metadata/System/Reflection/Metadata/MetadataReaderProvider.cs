namespace System.Reflection.Metadata;

internal sealed class MetadataReaderProvider : IDisposable
{
	private MemoryBlockProvider _blockProviderOpt; //Field offset: 0x10
	private AbstractMemoryBlock _lazyMetadataBlock; //Field offset: 0x18
	private MetadataReader _lazyMetadataReader; //Field offset: 0x20
	private readonly object _metadataReaderGuard; //Field offset: 0x28

	private MetadataReaderProvider(AbstractMemoryBlock metadataBlock) { }

	private MetadataReaderProvider(MemoryBlockProvider blockProvider) { }

	private static bool CanReuseReader(MetadataReader reader, MetadataReaderOptions options, MetadataStringDecoder utf8DecoderOpt) { }

	public override void Dispose() { }

	[NullableContext(1)]
	public static MetadataReaderProvider FromMetadataStream(Stream stream, MetadataStreamOptions options = 0, int size = 0) { }

	[NullableContext(1)]
	public static MetadataReaderProvider FromPortablePdbStream(Stream stream, MetadataStreamOptions options = 0, int size = 0) { }

	[NullableContext(1)]
	internal AbstractMemoryBlock GetMetadataBlock() { }

	[NullableContext(1)]
	public MetadataReader GetMetadataReader(MetadataReaderOptions options = 1, MetadataStringDecoder utf8Decoder = null) { }

}

