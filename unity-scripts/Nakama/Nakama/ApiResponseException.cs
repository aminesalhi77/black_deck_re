using System;

namespace Nakama;

public sealed class ApiResponseException : Exception
{
	public long StatusCode { get; }

	public int GrpcStatusCode { get; }

	public ApiResponseException(long statusCode, string content, int grpcCode)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
