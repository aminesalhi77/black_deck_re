using System.IO;
using System.IO.Compression;

namespace Grpc.Net.Compression;

public interface ICompressionProvider
{
	string EncodingName { get; }

	Stream CreateCompressionStream(Stream stream, CompressionLevel? compressionLevel);

	Stream CreateDecompressionStream(Stream stream);
}
