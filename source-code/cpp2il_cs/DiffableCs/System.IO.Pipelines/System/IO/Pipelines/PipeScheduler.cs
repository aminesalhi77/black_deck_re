namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
public abstract class PipeScheduler
{
	private static readonly ThreadPoolScheduler s_threadPoolScheduler; //Field offset: 0x0
	private static readonly InlineScheduler s_inlineScheduler; //Field offset: 0x8

	public static PipeScheduler Inline
	{
		 get { } //Length: 88
	}

	public static PipeScheduler ThreadPool
	{
		 get { } //Length: 88
	}

	private static PipeScheduler() { }

	protected PipeScheduler() { }

	public static PipeScheduler get_Inline() { }

	public static PipeScheduler get_ThreadPool() { }

	[NullableContext(2)]
	public abstract void Schedule(Action<Object> action, object state) { }

	[NullableContext(2)]
	internal override void UnsafeSchedule(Action<Object> action, object state) { }

}

