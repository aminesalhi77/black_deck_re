namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(2)]
internal sealed class InlineScheduler : PipeScheduler
{

	public InlineScheduler() { }

	public virtual void Schedule(Action<Object> action, object state) { }

	internal virtual void UnsafeSchedule(Action<Object> action, object state) { }

}

