namespace System.IO.Pipelines;

[Extension]
internal static class StreamExtensions
{
	[CompilerGenerated]
	private struct <FinishWriteAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task writeTask; //Field offset: 0x20
		public Byte[] localBuffer; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<FinishWriteAsync>d__3))]
	private static Task FinishWriteAsync(Task writeTask, Byte[] localBuffer) { }

	[Extension]
	public static ValueTask WriteAsync(Stream stream, ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

}

