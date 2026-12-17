using System.IO;
using System.IO.Compression;

namespace Grpc.Net.Compression;

public sealed class GzipCompressionProvider : ICompressionProvider
{
	private readonly CompressionLevel _defaultCompressionLevel;

	public string EncodingName => null;

	public GzipCompressionProvider(CompressionLevel defaultCompressionLevel)
	{
	}

	public Stream CreateCompressionStream(Stream stream, CompressionLevel? compressionLevel)
	{
		return null;
	}

	public Stream CreateDecompressionStream(Stream stream)
	{
		return null;
	}
}
