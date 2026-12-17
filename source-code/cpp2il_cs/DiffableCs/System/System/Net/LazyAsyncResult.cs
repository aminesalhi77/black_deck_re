namespace System.Net;

internal class LazyAsyncResult : IAsyncResult
{
	private class ThreadContext
	{
		internal int m_NestedIOCount; //Field offset: 0x10

		public ThreadContext() { }

	}

	[ThreadStatic]
	private static ThreadContext t_ThreadContext; //Field offset: 0x80000000
	private const int c_HighBit = -2147483648; //Field offset: 0x0
	private const int c_ForceAsyncCount = 50; //Field offset: 0x0
	private object m_AsyncObject; //Field offset: 0x10
	private object m_AsyncState; //Field offset: 0x18
	private AsyncCallback m_AsyncCallback; //Field offset: 0x20
	private object m_Result; //Field offset: 0x28
	private int m_ErrorCode; //Field offset: 0x30
	private int m_IntCompleted; //Field offset: 0x34
	private bool m_EndCalled; //Field offset: 0x38
	private bool m_UserEvent; //Field offset: 0x39
	private object m_Event; //Field offset: 0x40

	protected AsyncCallback AsyncCallback
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal object AsyncObject
	{
		internal get { } //Length: 8
	}

	public override object AsyncState
	{
		 get { } //Length: 8
	}

	public override WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 156
	}

	public override bool CompletedSynchronously
	{
		 get { } //Length: 48
	}

	private static ThreadContext CurrentThreadContext
	{
		private get { } //Length: 148
	}

	internal bool EndCalled
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	internal int ErrorCode
	{
		internal get { } //Length: 8
		internal set { } //Length: 8
	}

	internal bool InternalPeekCompleted
	{
		internal get { } //Length: 16
	}

	public override bool IsCompleted
	{
		 get { } //Length: 48
	}

	internal object Result
	{
		internal get { } //Length: 116
		internal set { } //Length: 8
	}

	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack) { }

	internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack, object result) { }

	protected override void Cleanup() { }

	protected override void Complete(IntPtr userToken) { }

	[Conditional("DEBUG")]
	protected void DebugProtectState(bool protect) { }

	protected AsyncCallback get_AsyncCallback() { }

	internal object get_AsyncObject() { }

	public override object get_AsyncState() { }

	public override WaitHandle get_AsyncWaitHandle() { }

	public override bool get_CompletedSynchronously() { }

	private static ThreadContext get_CurrentThreadContext() { }

	internal bool get_EndCalled() { }

	internal int get_ErrorCode() { }

	internal bool get_InternalPeekCompleted() { }

	public override bool get_IsCompleted() { }

	internal object get_Result() { }

	internal void InternalCleanup() { }

	internal object InternalWaitForCompletion() { }

	internal void InvokeCallback(object result) { }

	internal void InvokeCallback() { }

	private bool LazilyCreateEvent(out ManualResetEvent waitHandle) { }

	protected void ProtectedInvokeCallback(object result, IntPtr userToken) { }

	protected void set_AsyncCallback(AsyncCallback value) { }

	internal void set_EndCalled(bool value) { }

	internal void set_ErrorCode(int value) { }

	internal void set_Result(object value) { }

	private object WaitForCompletion(bool snap) { }

	private void WorkerThreadComplete(object state) { }

}

