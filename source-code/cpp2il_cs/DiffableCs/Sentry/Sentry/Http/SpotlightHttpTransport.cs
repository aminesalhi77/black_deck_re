namespace Sentry.Http;

[Nullable(0)]
[NullableContext(1)]
internal class SpotlightHttpTransport : HttpTransport
{
	[CompilerGenerated]
	private struct <SendEnvelopeAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public SpotlightHttpTransport <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private Task <sentryTask>5__2; //Field offset: 0x38
		[Nullable(0)]
		private Envelope <processedEnvelope>5__3; //Field offset: 0x40
		[Nullable(0)]
		private HttpRequestMessage <request>5__4; //Field offset: 0x48
		[Nullable(0)]
		private HttpResponseMessage <response>5__5; //Field offset: 0x50
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x58
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ITransport _inner; //Field offset: 0x48
	private readonly SentryOptions _options; //Field offset: 0x50
	private readonly HttpClient _httpClient; //Field offset: 0x58
	private readonly Uri _spotlightUrl; //Field offset: 0x60
	private readonly ISystemClock _clock; //Field offset: 0x68

	public SpotlightHttpTransport(ITransport inner, SentryOptions options, HttpClient httpClient, Uri spotlightUrl, ISystemClock clock) { }

	protected private virtual HttpRequestMessage CreateRequest(Envelope envelope) { }

	[AsyncStateMachine(typeof(<SendEnvelopeAsync>d__7))]
	public virtual Task SendEnvelopeAsync(Envelope envelope, CancellationToken cancellationToken = null) { }

}

