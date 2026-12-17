namespace Grpc.Net.Compression;

[NullableContext(1)]
public interface ICompressionProvider
{

	public string EncodingName
	{
		 get { } //Length: 0
	}

	public Stream CreateCompressionStream(Stream stream, Nullable<CompressionLevel> compressionLevel) { }

	public Stream CreateDecompressionStream(Stream stream) { }

	public string get_EncodingName() { }

}

