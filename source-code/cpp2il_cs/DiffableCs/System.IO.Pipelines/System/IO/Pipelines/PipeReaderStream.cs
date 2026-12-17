namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PipeReaderStream : Stream
{
	[CompilerGenerated]
	private struct <ReadAsyncInternal>d__28 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public PipeReaderStream <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		public Memory<Byte> buffer; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter<ReadResult> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PipeReader _pipeReader; //Field offset: 0x28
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

	public PipeReaderStream(PipeReader pipeReader, bool leaveOpen) { }

	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int EndRead(IAsyncResult asyncResult) { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	[CompilerGenerated]
	internal bool get_LeaveOpen() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	private int HandleReadResult(ReadResult result, Span<Byte> buffer) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ReadAsyncInternal>d__28))]
	private ValueTask<Int32> ReadAsyncInternal(Memory<Byte> buffer, CancellationToken cancellationToken) { }

	public virtual int ReadByte() { }

	private int ReadInternal(Span<Byte> buffer) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	[CompilerGenerated]
	internal void set_LeaveOpen(bool value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

