namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class PartialStream : Stream
{
	[CompilerGenerated]
	private struct <ReadAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public PartialStream <>4__this; //Field offset: 0x20
		public int count; //Field offset: 0x28
		[Nullable(0)]
		public Byte[] buffer; //Field offset: 0x30
		public int offset; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Stream _innerStream; //Field offset: 0x28
	private readonly long _offset; //Field offset: 0x30
	private readonly Nullable<Int64> _length; //Field offset: 0x38
	private long _position; //Field offset: 0x48

	public virtual bool CanRead
	{
		 get { } //Length: 32
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 32
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public virtual long Length
	{
		 get { } //Length: 116
	}

	public virtual long Position
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public PartialStream(Stream innerStream, long offset, Nullable<Int64> length) { }

	[ExcludeFromCodeCoverage]
	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	[ExcludeFromCodeCoverage]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[AsyncStateMachine(typeof(<ReadAsync>d__16))]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	[ExcludeFromCodeCoverage]
	public virtual void SetLength(long value) { }

	[ExcludeFromCodeCoverage]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

