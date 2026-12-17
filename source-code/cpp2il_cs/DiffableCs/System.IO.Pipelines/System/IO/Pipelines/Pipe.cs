namespace System.IO.Pipelines;

[Nullable(0)]
[NullableContext(1)]
public sealed class Pipe
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__100_0(object state) { }

		internal void <.cctor>b__100_1(object state) { }

		internal void <.cctor>b__100_2(object state) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass67_0
	{
		public BufferSegment returnEnd; //Field offset: 0x0
		public Pipe <>4__this; //Field offset: 0x8

	}

	private sealed class DefaultPipeReader : PipeReader, IValueTaskSource<ReadResult>
	{
		private readonly Pipe _pipe; //Field offset: 0x18

		public DefaultPipeReader(Pipe pipe) { }

		public virtual void AdvanceTo(SequencePosition consumed) { }

		public virtual void Complete(Exception exception = null) { }

		public override ReadResult GetResult(short token) { }

		public override ValueTaskSourceStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

		public virtual ValueTask<ReadResult> ReadAsync(CancellationToken cancellationToken = null) { }

	}

	private sealed class DefaultPipeWriter : PipeWriter, IValueTaskSource<FlushResult>
	{
		private readonly Pipe _pipe; //Field offset: 0x18

		public DefaultPipeWriter(Pipe pipe) { }

		public virtual void Advance(int bytes) { }

		public virtual void Complete(Exception exception = null) { }

		public virtual ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = null) { }

		public override FlushResult GetResult(short token) { }

		public virtual Span<Byte> GetSpan(int sizeHint = 0) { }

		public override ValueTaskSourceStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

		public virtual ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<Byte> source, CancellationToken cancellationToken = null) { }

	}

	private static readonly Action<Object> s_signalReaderAwaitable; //Field offset: 0x0
	private static readonly Action<Object> s_signalWriterAwaitable; //Field offset: 0x8
	private static readonly Action<Object> s_invokeCompletionCallbacks; //Field offset: 0x10
	private static readonly ContextCallback s_executionContextRawCallback; //Field offset: 0x18
	private static readonly SendOrPostCallback s_syncContextExecutionContextCallback; //Field offset: 0x20
	private static readonly SendOrPostCallback s_syncContextExecuteWithoutExecutionContextCallback; //Field offset: 0x28
	private static readonly Action<Object> s_scheduleWithExecutionContextCallback; //Field offset: 0x30
	private BufferSegmentStack _bufferSegmentPool; //Field offset: 0x10
	private readonly DefaultPipeReader _reader; //Field offset: 0x20
	private readonly DefaultPipeWriter _writer; //Field offset: 0x28
	private readonly PipeOptions _options; //Field offset: 0x30
	private readonly object _sync; //Field offset: 0x38
	private long _unconsumedBytes; //Field offset: 0x40
	private long _unflushedBytes; //Field offset: 0x48
	private PipeAwaitable _readerAwaitable; //Field offset: 0x50
	private PipeAwaitable _writerAwaitable; //Field offset: 0x90
	private PipeCompletion _writerCompletion; //Field offset: 0xD0
	private PipeCompletion _readerCompletion; //Field offset: 0xE0
	private long _lastExaminedIndex; //Field offset: 0xF0
	private BufferSegment _readHead; //Field offset: 0xF8
	private int _readHeadIndex; //Field offset: 0x100
	private bool _disposed; //Field offset: 0x104
	private BufferSegment _readTail; //Field offset: 0x108
	private int _readTailIndex; //Field offset: 0x110
	private int _minimumReadBytes; //Field offset: 0x114
	private BufferSegment _writingHead; //Field offset: 0x118
	private Memory<Byte> _writingHeadMemory; //Field offset: 0x120
	private int _writingHeadBytesBuffered; //Field offset: 0x130
	private PipeOperationState _operationState; //Field offset: 0x134

	private int MinimumSegmentSize
	{
		private get { } //Length: 28
	}

	private long PauseWriterThreshold
	{
		private get { } //Length: 28
	}

	public PipeReader Reader
	{
		 get { } //Length: 8
	}

	private PipeScheduler ReaderScheduler
	{
		private get { } //Length: 28
	}

	private long ResumeWriterThreshold
	{
		private get { } //Length: 28
	}

	private object SyncObj
	{
		private get { } //Length: 8
	}

	private bool UseSynchronizationContext
	{
		private get { } //Length: 28
	}

	public PipeWriter Writer
	{
		 get { } //Length: 8
	}

	private PipeScheduler WriterScheduler
	{
		private get { } //Length: 28
	}

	private static Pipe() { }

	public Pipe(PipeOptions options) { }

	[CompilerGenerated]
	private void <AdvanceReader>g__MoveReturnEndToNextBlock|67_0(ref <>c__DisplayClass67_0 unnamed_param_0) { }

	internal void Advance(int bytes) { }

	private void AdvanceCore(int bytesWritten) { }

	internal void AdvanceReader(in SequencePosition consumed, in SequencePosition examined) { }

	internal void AdvanceReader(in SequencePosition consumed) { }

	private void AdvanceReader(BufferSegment consumedSegment, int consumedIndex, BufferSegment examinedSegment, int examinedIndex) { }

	private BufferSegment AllocateSegment(int sizeHint) { }

	private void AllocateWriteHeadIfNeeded(int sizeHint) { }

	private void AllocateWriteHeadSynchronized(int sizeHint) { }

	internal bool CommitUnsynchronized() { }

	private void CompletePipe() { }

	[NullableContext(2)]
	internal void CompleteReader(Exception exception) { }

	[NullableContext(2)]
	internal void CompleteWriter(Exception exception) { }

	private BufferSegment CreateSegmentUnsynchronized() { }

	private static void ExecuteWithExecutionContext(object state) { }

	private static void ExecuteWithoutExecutionContext(object state) { }

	[NullableContext(0)]
	internal ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken) { }

	private int get_MinimumSegmentSize() { }

	private long get_PauseWriterThreshold() { }

	public PipeReader get_Reader() { }

	private PipeScheduler get_ReaderScheduler() { }

	private long get_ResumeWriterThreshold() { }

	private object get_SyncObj() { }

	private bool get_UseSynchronizationContext() { }

	public PipeWriter get_Writer() { }

	private PipeScheduler get_WriterScheduler() { }

	internal FlushResult GetFlushAsyncResult() { }

	internal ValueTaskSourceStatus GetFlushAsyncStatus() { }

	private void GetFlushResult(ref FlushResult result) { }

	internal ReadResult GetReadAsyncResult() { }

	internal ValueTaskSourceStatus GetReadAsyncStatus() { }

	private void GetReadResult(out ReadResult result) { }

	private int GetSegmentSize(int sizeHint, int maxBufferSize = 2147483647) { }

	[NullableContext(0)]
	internal Span<Byte> GetSpan(int sizeHint) { }

	[NullableContext(2)]
	internal void OnFlushAsyncCompleted(Action<Object> continuation, object state, ValueTaskSourceOnCompletedFlags flags) { }

	[NullableContext(2)]
	internal void OnReadAsyncCompleted(Action<Object> continuation, object state, ValueTaskSourceOnCompletedFlags flags) { }

	private void PrepareFlushUnsynchronized(out CompletionData completionData, out ValueTask<FlushResult>& result, CancellationToken cancellationToken) { }

	[NullableContext(0)]
	internal ValueTask<ReadResult> ReadAsync(CancellationToken token) { }

	private void ReaderCancellationRequested() { }

	private void RentMemory(BufferSegment segment, int sizeHint) { }

	private void ReturnSegmentUnsynchronized(BufferSegment segment) { }

	private static void ScheduleCallbacks(PipeScheduler scheduler, PipeCompletionCallbacks completionCallbacks) { }

	private static void ScheduleWithContext(PipeScheduler scheduler, in CompletionData completionData) { }

	private static void TrySchedule(PipeScheduler scheduler, in CompletionData completionData) { }

	[NullableContext(0)]
	internal ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<Byte> source, CancellationToken cancellationToken) { }

	private void WriteMultiSegment(ReadOnlySpan<Byte> source) { }

	private void WriterCancellationRequested() { }

}

