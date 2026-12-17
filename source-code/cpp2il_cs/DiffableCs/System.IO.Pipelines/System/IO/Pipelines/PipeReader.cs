namespace System.IO.Pipelines;

public abstract class PipeReader
{
	[CompilerGenerated]
	private struct <<CopyToAsync>g__Awaited|15_1>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder<FlushResult> <>t__builder; //Field offset: 0x8
		public ValueTask writeTask; //Field offset: 0x28
		private ConfiguredValueTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Stream, ReadOnlyMemory`1<Byte>, CancellationToken, ValueTask`1<FlushResult>> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ValueTask<FlushResult> <CopyToAsync>b__15_0(Stream destination, ReadOnlyMemory<Byte> memory, CancellationToken cancellationToken) { }

	}

	[CompilerGenerated]
	private struct <CopyToAsyncCore>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public PipeReader <>4__this; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		public Func<TStream, ReadOnlyMemory`1<Byte>, CancellationToken, ValueTask`1<FlushResult>> writeAsync; //Field offset: 0x0
		public TStream destination; //Field offset: 0x0
		private ReadResult <result>5__2; //Field offset: 0x0
		private ReadOnlySequence<Byte> <buffer>5__3; //Field offset: 0x0
		private SequencePosition <position>5__4; //Field offset: 0x0
		private SequencePosition <consumed>5__5; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter<ReadResult> <>u__1; //Field offset: 0x0
		private ConfiguredValueTaskAwaiter<FlushResult> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private PipeReaderStream _stream; //Field offset: 0x10

	protected PipeReader() { }

	[AsyncStateMachine(typeof(<<CopyToAsync>g__Awaited|15_1>d))]
	[CompilerGenerated]
	internal static ValueTask<FlushResult> <CopyToAsync>g__Awaited|15_1(ValueTask writeTask) { }

	public abstract void AdvanceTo(SequencePosition consumed) { }

	[NullableContext(1)]
	public override Stream AsStream(bool leaveOpen = false) { }

	[NullableContext(2)]
	public abstract void Complete(Exception exception = null) { }

	[NullableContext(2)]
	public override ValueTask CompleteAsync(Exception exception = null) { }

	[NullableContext(1)]
	public override Task CopyToAsync(Stream destination, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<CopyToAsyncCore>d__16`1))]
	private Task CopyToAsyncCore(TStream destination, Func<TStream, ReadOnlyMemory`1<Byte>, CancellationToken, ValueTask`1<FlushResult>> writeAsync, CancellationToken cancellationToken) { }

	public abstract ValueTask<ReadResult> ReadAsync(CancellationToken cancellationToken = null) { }

}

