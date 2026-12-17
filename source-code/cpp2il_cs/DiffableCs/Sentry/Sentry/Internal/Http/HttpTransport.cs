namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class HttpTransport : HttpTransportBase, ITransport
{
	[CompilerGenerated]
	private struct <SendEnvelopeAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private Envelope <processedEnvelope>5__2; //Field offset: 0x38
		[Nullable(0)]
		private HttpRequestMessage <request>5__3; //Field offset: 0x40
		[Nullable(0)]
		private HttpResponseMessage <response>5__4; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x60

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly HttpClient _httpClient; //Field offset: 0x40

	public HttpTransport(SentryOptions options, HttpClient httpClient) { }

	[AsyncStateMachine(typeof(<SendEnvelopeAsync>d__3))]
	public override Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

}

