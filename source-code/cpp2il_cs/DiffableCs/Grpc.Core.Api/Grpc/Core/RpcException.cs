namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public class RpcException : Exception
{
	private readonly Status status; //Field offset: 0x90
	private readonly Metadata trailers; //Field offset: 0xA8

	public Status Status
	{
		 get { } //Length: 20
	}

	public StatusCode StatusCode
	{
		 get { } //Length: 84
	}

	public Metadata Trailers
	{
		 get { } //Length: 8
	}

	public RpcException(Status status) { }

	public RpcException(Status status, Metadata trailers) { }

	public RpcException(Status status, Metadata trailers, string message) { }

	public Status get_Status() { }

	public StatusCode get_StatusCode() { }

	public Metadata get_Trailers() { }

}

