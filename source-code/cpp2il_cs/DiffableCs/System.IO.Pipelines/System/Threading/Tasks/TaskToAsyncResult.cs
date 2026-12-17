namespace System.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
internal static class TaskToAsyncResult
{
	private sealed class TaskAsyncResult : IAsyncResult
	{
		internal readonly Task _task; //Field offset: 0x10
		private readonly AsyncCallback _callback; //Field offset: 0x18
		[CompilerGenerated]
		private readonly object <AsyncState>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private readonly bool <CompletedSynchronously>k__BackingField; //Field offset: 0x28

		public override object AsyncState
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override WaitHandle AsyncWaitHandle
		{
			 get { } //Length: 164
		}

		public override bool CompletedSynchronously
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override bool IsCompleted
		{
			 get { } //Length: 28
		}

		internal TaskAsyncResult(Task task, object state, AsyncCallback callback) { }

		[CompilerGenerated]
		private void <.ctor>b__2_0() { }

		[CompilerGenerated]
		public override object get_AsyncState() { }

		public override WaitHandle get_AsyncWaitHandle() { }

		[CompilerGenerated]
		public override bool get_CompletedSynchronously() { }

		public override bool get_IsCompleted() { }

	}


	public static IAsyncResult Begin(Task task, AsyncCallback callback, object state) { }

	public static void End(IAsyncResult asyncResult) { }

	public static TResult End(IAsyncResult asyncResult) { }

	public static Task Unwrap(IAsyncResult asyncResult) { }

	public static Task<TResult> Unwrap(IAsyncResult asyncResult) { }

}

