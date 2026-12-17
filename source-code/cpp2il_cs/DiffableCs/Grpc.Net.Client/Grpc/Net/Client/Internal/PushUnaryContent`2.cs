namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PushUnaryContent : HttpContent
{
	[CompilerGenerated]
	private struct <WriteMessageCore>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Task writeMessageTask; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly TRequest _request; //Field offset: 0x0
	private readonly Func<TRequest, Stream, Task> _startCallback; //Field offset: 0x0

	public PushUnaryContent`2(TRequest request, Func<TRequest, Stream, Task> startCallback) { }

	protected virtual Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	protected virtual bool TryComputeLength(out long length) { }

	[AsyncStateMachine(typeof(<WriteMessageCore>d__4))]
	private static Task WriteMessageCore(Task writeMessageTask) { }

}

