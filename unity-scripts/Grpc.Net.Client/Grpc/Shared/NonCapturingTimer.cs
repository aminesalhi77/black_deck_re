using System;
using System.Threading;

namespace Grpc.Shared;

internal static class NonCapturingTimer
{
	public static Timer Create(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
	{
		return null;
	}
}
