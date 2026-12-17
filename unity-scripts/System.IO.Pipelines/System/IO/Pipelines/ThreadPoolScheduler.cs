namespace System.IO.Pipelines;

internal sealed class ThreadPoolScheduler : PipeScheduler
{
	public override void Schedule(Action<object> action, object state)
	{
	}
}
