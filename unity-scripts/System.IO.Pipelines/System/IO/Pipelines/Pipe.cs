using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;

namespace System.IO.Pipelines;

public sealed class Pipe
{
	private sealed class DefaultPipeReader : PipeReader, IValueTaskSource<ReadResult>
	{
		private readonly Pipe _pipe;

		public DefaultPipeReader(Pipe pipe)
		{
		}

		public override ValueTask<ReadResult> ReadAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return default;
		}

		public override void AdvanceTo(SequencePosition consumed)
		{
		}

		public override void Complete(Exception exception = null)
		{
		}

		public ValueTaskSourceStatus GetStatus(short token)
		{
			return ValueTaskSourceStatus.Pending;
		}

		public ReadResult GetResult(short token)
		{
			return default;
		}

		public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
		}
	}

	private sealed class DefaultPipeWriter : PipeWriter, IValueTaskSource<FlushResult>
	{
		private readonly Pipe _pipe;

		public DefaultPipeWriter(Pipe pipe)
		{
		}

		public override void Complete(Exception exception = null)
		{
		}

		public override ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = default(CancellationToken))
		{
			return default;
		}

		public override void Advance(int bytes)
		{
		}

		public override Span<byte> GetSpan(int sizeHint = 0)
		{
			return default;
		}

		public ValueTaskSourceStatus GetStatus(short token)
		{
			return ValueTaskSourceStatus.Pending;
		}

		public FlushResult GetResult(short token)
		{
			return default;
		}

		public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
		}

		public override ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<byte> source, CancellationToken cancellationToken = default(CancellationToken))
		{
			return default;
		}
	}

	private static readonly Action<object> s_signalReaderAwaitable;

	private static readonly Action<object> s_signalWriterAwaitable;

	private static readonly Action<object> s_invokeCompletionCallbacks;

	private static readonly ContextCallback s_executionContextRawCallback;

	private static readonly SendOrPostCallback s_syncContextExecutionContextCallback;

	private static readonly SendOrPostCallback s_syncContextExecuteWithoutExecutionContextCallback;

	private static readonly Action<object> s_scheduleWithExecutionContextCallback;

	private BufferSegmentStack _bufferSegmentPool;

	private readonly DefaultPipeReader _reader;

	private readonly DefaultPipeWriter _writer;

	private readonly PipeOptions _options;

	private readonly object _sync;

	private long _unconsumedBytes;

	private long _unflushedBytes;

	private PipeAwaitable _readerAwaitable;

	private PipeAwaitable _writerAwaitable;

	private PipeCompletion _writerCompletion;

	private PipeCompletion _readerCompletion;

	private long _lastExaminedIndex;

	private BufferSegment _readHead;

	private int _readHeadIndex;

	private bool _disposed;

	private BufferSegment _readTail;

	private int _readTailIndex;

	private int _minimumReadBytes;

	private BufferSegment _writingHead;

	private Memory<byte> _writingHeadMemory;

	private int _writingHeadBytesBuffered;

	private PipeOperationState _operationState;

	private bool UseSynchronizationContext => false;

	private int MinimumSegmentSize => 0;

	private long PauseWriterThreshold => 0L;

	private long ResumeWriterThreshold => 0L;

	private PipeScheduler ReaderScheduler => null;

	private PipeScheduler WriterScheduler => null;

	private object SyncObj => null;

	public PipeReader Reader => null;

	public PipeWriter Writer => null;

	public Pipe(PipeOptions options)
	{
	}

	internal Span<byte> GetSpan(int sizeHint)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void AllocateWriteHeadIfNeeded(int sizeHint)
	{
	}

	private void AllocateWriteHeadSynchronized(int sizeHint)
	{
	}

	private BufferSegment AllocateSegment(int sizeHint)
	{
		return null;
	}

	private void RentMemory(BufferSegment segment, int sizeHint)
	{
	}

	private int GetSegmentSize(int sizeHint, int maxBufferSize = int.MaxValue)
	{
		return 0;
	}

	private BufferSegment CreateSegmentUnsynchronized()
	{
		return null;
	}

	private void ReturnSegmentUnsynchronized(BufferSegment segment)
	{
	}

	internal bool CommitUnsynchronized()
	{
		return false;
	}

	internal void Advance(int bytes)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void AdvanceCore(int bytesWritten)
	{
	}

	internal ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken)
	{
		return default;
	}

	private void PrepareFlushUnsynchronized(out CompletionData completionData, out ValueTask<FlushResult> result, CancellationToken cancellationToken)
	{
		completionData = default;
		result = default;
	}

	internal void CompleteWriter(Exception? exception)
	{
	}

	internal void AdvanceReader(in SequencePosition consumed)
	{
	}

	internal void AdvanceReader(in SequencePosition consumed, in SequencePosition examined)
	{
	}

	private void AdvanceReader(BufferSegment consumedSegment, int consumedIndex, BufferSegment examinedSegment, int examinedIndex)
	{
	}

	internal void CompleteReader(Exception? exception)
	{
	}

	internal ValueTask<ReadResult> ReadAsync(CancellationToken token)
	{
		return default;
	}

	private static void ScheduleCallbacks(PipeScheduler scheduler, PipeCompletionCallbacks completionCallbacks)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static void TrySchedule(PipeScheduler scheduler, in CompletionData completionData)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void ScheduleWithContext(PipeScheduler scheduler, in CompletionData completionData)
	{
	}

	private static void ExecuteWithoutExecutionContext(object state)
	{
	}

	private static void ExecuteWithExecutionContext(object state)
	{
	}

	private void CompletePipe()
	{
	}

	internal ValueTaskSourceStatus GetReadAsyncStatus()
	{
		return ValueTaskSourceStatus.Pending;
	}

	internal void OnReadAsyncCompleted(Action<object?> continuation, object? state, ValueTaskSourceOnCompletedFlags flags)
	{
	}

	internal ReadResult GetReadAsyncResult()
	{
		return default;
	}

	private void GetReadResult(out ReadResult result)
	{
		result = default;
	}

	internal ValueTaskSourceStatus GetFlushAsyncStatus()
	{
		return ValueTaskSourceStatus.Pending;
	}

	internal FlushResult GetFlushAsyncResult()
	{
		return default;
	}

	private void GetFlushResult(ref FlushResult result)
	{
	}

	internal ValueTask<FlushResult> WriteAsync(ReadOnlyMemory<byte> source, CancellationToken cancellationToken)
	{
		return default;
	}

	private void WriteMultiSegment(ReadOnlySpan<byte> source)
	{
	}

	internal void OnFlushAsyncCompleted(Action<object?> continuation, object? state, ValueTaskSourceOnCompletedFlags flags)
	{
	}

	private void ReaderCancellationRequested()
	{
	}

	private void WriterCancellationRequested()
	{
	}
}
