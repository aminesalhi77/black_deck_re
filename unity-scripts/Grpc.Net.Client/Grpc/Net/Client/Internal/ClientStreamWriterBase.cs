namespace Grpc.Net.Client.Internal;

internal abstract class ClientStreamWriterBase<TRequest> where TRequest : class
{
	public void Dispose()
	{
	}
}
