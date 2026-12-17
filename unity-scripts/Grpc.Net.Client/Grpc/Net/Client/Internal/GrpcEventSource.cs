using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class GrpcEventSource : EventSource
{
	public static readonly GrpcEventSource Log;

	private long _totalCalls;

	private long _currentCalls;

	private long _messageSent;

	private long _messageReceived;

	private long _callsFailed;

	private long _callsDeadlineExceeded;

	internal GrpcEventSource()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(1, Level = EventLevel.Verbose)]
	public void CallStart(string method)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(2, Level = EventLevel.Verbose)]
	public void CallStop()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(3, Level = EventLevel.Error)]
	public void CallFailed(StatusCode statusCode)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(4, Level = EventLevel.Error)]
	public void CallDeadlineExceeded()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(5, Level = EventLevel.Verbose)]
	public void MessageSent()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Event(6, Level = EventLevel.Verbose)]
	public void MessageReceived()
	{
	}
}
