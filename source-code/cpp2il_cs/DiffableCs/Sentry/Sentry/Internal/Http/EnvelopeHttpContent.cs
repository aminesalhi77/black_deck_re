namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class EnvelopeHttpContent : SerializableHttpContent
{
	[CompilerGenerated]
	private struct <SerializeToStreamAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public EnvelopeHttpContent <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Envelope _envelope; //Field offset: 0x30
	[Nullable(2)]
	private readonly IDiagnosticLogger _logger; //Field offset: 0x38
	private readonly ISystemClock _clock; //Field offset: 0x40

	public EnvelopeHttpContent(Envelope envelope, IDiagnosticLogger logger, ISystemClock clock) { }

	protected virtual void SerializeToStream(Stream stream, TransportContext context, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<SerializeToStreamAsync>d__4))]
	protected virtual Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

	protected virtual bool TryComputeLength(out long length) { }

}

