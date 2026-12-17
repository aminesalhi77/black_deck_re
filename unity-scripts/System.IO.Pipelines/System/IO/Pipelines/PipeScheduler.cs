namespace System.IO.Pipelines;

public abstract class PipeScheduler
{
	private static readonly ThreadPoolScheduler s_threadPoolScheduler;

	private static readonly InlineScheduler s_inlineScheduler;

	public static PipeScheduler ThreadPool => null;

	public static PipeScheduler Inline => null;

	public abstract void Schedule(Action<object?> action, object? state);

	internal virtual void UnsafeSchedule(Action<object?> action, object? state)
	{
	}
}
