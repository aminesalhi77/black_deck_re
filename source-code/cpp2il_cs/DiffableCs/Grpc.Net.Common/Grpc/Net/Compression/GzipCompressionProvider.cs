namespace Grpc.Net.Compression;

[Nullable(0)]
[NullableContext(1)]
public sealed class GzipCompressionProvider : ICompressionProvider
{
	private readonly CompressionLevel _defaultCompressionLevel; //Field offset: 0x10

	public override string EncodingName
	{
		 get { } //Length: 64
	}

	public GzipCompressionProvider(CompressionLevel defaultCompressionLevel) { }

	public override Stream CreateCompressionStream(Stream stream, Nullable<CompressionLevel> compressionLevel) { }

	public override Stream CreateDecompressionStream(Stream stream) { }

	public override string get_EncodingName() { }

}

