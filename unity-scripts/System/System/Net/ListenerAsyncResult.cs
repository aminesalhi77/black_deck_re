using System.Threading;

namespace System.Net;

internal class ListenerAsyncResult : IAsyncResult
{
	private ManualResetEvent handle;

	private bool synch;

	private bool completed;

	private AsyncCallback cb;

	private object state;

	private Exception exception;

	private HttpListenerContext context;

	private object locker;

	private ListenerAsyncResult forward;

	internal bool EndCalled;

	internal bool InGet;

	private static WaitCallback InvokeCB;

	public object AsyncState => null;

	public WaitHandle AsyncWaitHandle => null;

	public bool CompletedSynchronously => false;

	public bool IsCompleted => false;

	public ListenerAsyncResult(AsyncCallback cb, object state)
	{
	}

	internal void Complete(Exception exc)
	{
	}

	private static void InvokeCallback(object o)
	{
	}

	internal void Complete(HttpListenerContext context)
	{
	}

	internal void Complete(HttpListenerContext context, bool synch)
	{
	}

	internal HttpListenerContext GetContext()
	{
		return null;
	}
}
