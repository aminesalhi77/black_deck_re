using System.Threading;

namespace System.Net;

internal class HttpStreamAsyncResult : IAsyncResult
{
	private object locker;

	private ManualResetEvent handle;

	private bool completed;

	internal byte[] Buffer;

	internal int Offset;

	internal int Count;

	internal AsyncCallback Callback;

	internal object State;

	internal int SynchRead;

	internal Exception Error;

	public object AsyncState => null;

	public WaitHandle AsyncWaitHandle => null;

	public bool CompletedSynchronously => false;

	public bool IsCompleted => false;

	public void Complete(Exception e)
	{
	}

	public void Complete()
	{
	}
}
