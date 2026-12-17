namespace System.Threading.Tasks;

internal static class TaskToAsyncResult
{
	private sealed class TaskAsyncResult : IAsyncResult
	{
		internal readonly Task _task;

		private readonly AsyncCallback _callback;

		public object AsyncState { get; }

		public bool CompletedSynchronously { get; }

		public bool IsCompleted => false;

		public WaitHandle AsyncWaitHandle => null;

		internal TaskAsyncResult(Task task, object state, AsyncCallback callback)
		{
		}
	}

	public static IAsyncResult Begin(Task task, AsyncCallback? callback, object? state)
	{
		return null;
	}

	public static void End(IAsyncResult asyncResult)
	{
	}

	public static TResult End<TResult>(IAsyncResult asyncResult) where TResult : notnull
	{
		return default;
	}

	public static Task Unwrap(IAsyncResult asyncResult)
	{
		return null;
	}

	public static Task<TResult> Unwrap<TResult>(IAsyncResult asyncResult) where TResult : notnull
	{
		return null;
	}
}
