using System.IO;

namespace Grpc.Shared;

internal sealed class NonDisposableMemoryStream : MemoryStream
{
	protected override void Dispose(bool disposing)
	{
	}
}
