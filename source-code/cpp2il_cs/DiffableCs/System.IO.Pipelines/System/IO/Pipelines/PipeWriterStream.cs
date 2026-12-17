namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PipeWriterStream : Stream
{
	[CompilerGenerated]
	private struct <<GetFlushResultAsTask>g__AwaitTask|27_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ValueTask<FlushResult> valueTask; //Field offset: 0x20
		private ConfiguredValueTaskAwaiter<FlushResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PipeWriter _pipeWriter; //Field offset: 0x28
	[CompilerGenerated]
	private bool <LeaveOpen>k__BackingField; //Field offset: 0x30

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	internal bool LeaveOpen
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public virtual long Length
	{
		 get { } //Length: 56
	}

	public virtual long Position
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public PipeWriterStream(PipeWriter pipeWriter, bool leaveOpen) { }

	[AsyncStateMachine(typeof(<<GetFlushResultAsTask>g__AwaitTask|27_0>d))]
	[CompilerGenerated]
	[NullableContext(0)]
	internal static Task <GetFlushResultAsTask>g__AwaitTask|27_0(ValueTask<FlushResult> valueTask) { }

	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void EndWrite(IAsyncResult asyncResult) { }

	public virtual void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	[CompilerGenerated]
	internal bool get_LeaveOpen() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	private static Task GetFlushResultAsTask(ValueTask<FlushResult> valueTask) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	[CompilerGenerated]
	internal void set_LeaveOpen(bool value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

