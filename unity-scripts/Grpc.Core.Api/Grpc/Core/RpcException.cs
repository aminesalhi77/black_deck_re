using System;

namespace Grpc.Core;

public class RpcException : Exception
{
	private readonly Status status;

	private readonly Metadata trailers;

	public Status Status => default;

	public StatusCode StatusCode => StatusCode.OK;

	public Metadata Trailers => null;

	public RpcException(Status status)
	{
	}

	public RpcException(Status status, Metadata trailers)
	{
	}

	public RpcException(Status status, Metadata trailers, string message)
	{
	}
}
