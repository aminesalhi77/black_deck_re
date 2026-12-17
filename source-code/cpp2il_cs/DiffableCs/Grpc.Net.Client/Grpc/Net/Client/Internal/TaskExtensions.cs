namespace Grpc.Net.Client.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class TaskExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__2_0(Task t) { }

	}

	private static readonly Action<Task> IgnoreTaskContinuation; //Field offset: 0x0

	private static TaskExtensions() { }

	[Extension]
	public static void ObserveException(Task task) { }

}

