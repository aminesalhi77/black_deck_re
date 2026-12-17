namespace Grpc.Shared;

internal sealed class NonDisposableMemoryStream : MemoryStream
{

	public NonDisposableMemoryStream() { }

	protected virtual void Dispose(bool disposing) { }

}

