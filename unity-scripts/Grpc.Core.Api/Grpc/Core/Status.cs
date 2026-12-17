using System;
using System.Diagnostics;

namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
public struct Status
{
	public static readonly Status DefaultSuccess;

	public static readonly Status DefaultCancelled;

	public StatusCode StatusCode { get; } = StatusCode.OK;

	public string Detail { get; } = null;

	public Exception? DebugException { get; } = null;

	public Status(StatusCode statusCode, string detail)
	{
	}

	public Status(StatusCode statusCode, string detail, Exception? debugException)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
