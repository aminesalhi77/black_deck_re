namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal class YetAnotherHttpHttpContent : HttpContent
{
	[CompilerGenerated]
	private struct <SerializeToStreamAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public YetAnotherHttpHttpContent <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly RequestContext _requestContext; //Field offset: 0x30
	private readonly PipeReader _pipeReader; //Field offset: 0x38

	internal YetAnotherHttpHttpContent(RequestContext requestContext, PipeReader pipeReader) { }

	protected virtual Task<Stream> CreateContentReadStreamAsync() { }

	protected Task<Stream> CreateContentReadStreamAsync(CancellationToken cancellationToken) { }

	protected virtual void Dispose(bool disposing) { }

	protected virtual Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	[AsyncStateMachine(typeof(<SerializeToStreamAsync>d__4))]
	protected Task SerializeToStreamAsync(Stream stream, TransportContext context, CancellationToken cancellationToken) { }

	protected virtual bool TryComputeLength(out long length) { }

}

