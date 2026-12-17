namespace Grpc.Shared;

internal static class NonCapturingTimer
{

	[NullableContext(1)]
	public static Timer Create(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period) { }

}

