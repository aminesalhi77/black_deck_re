namespace System.IO.Pipelines;

internal sealed class ThreadPoolScheduler : PipeScheduler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static WaitCallback <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Schedule>b__0_0(object s) { }

	}


	public ThreadPoolScheduler() { }

	[NullableContext(1)]
	public virtual void Schedule(Action<Object> action, object state) { }

}

