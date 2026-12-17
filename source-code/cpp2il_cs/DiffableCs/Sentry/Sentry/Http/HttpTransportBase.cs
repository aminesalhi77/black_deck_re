namespace Sentry.Http;

[Nullable(0)]
[NullableContext(1)]
public abstract class HttpTransportBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<RateLimit, TimeSpan> <>9__16_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<EnvelopeItem, Boolean> <>9__22_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<JsonElement, String> <>9__24_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal TimeSpan <ExtractRateLimits>b__16_0(RateLimit rl) { }

		[NullableContext(0)]
		internal bool <IncrementDiscardsForHttpFailure>b__22_0(EnvelopeItem x) { }

		[NullableContext(0)]
		internal string <LogFailure>b__24_0(JsonElement j) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public DateTimeOffset now; //Field offset: 0x10
		[Nullable(0)]
		public EnvelopeItem item; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		[NullableContext(0)]
		internal bool <ProcessEnvelopeItem>b__0(KeyValuePair<RateLimitCategory, DateTimeOffset> kvp) { }

	}

	[CompilerGenerated]
	private struct <HandleFailureAsync>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpTransportBase <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public HttpResponseMessage response; //Field offset: 0x28
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private Nullable<SentryId> <eventId>5__2; //Field offset: 0x40
		[Nullable(0)]
		private ConfiguredTaskAwaiter<JsonElement> <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<String> <>u__2; //Field offset: 0x68
		[Nullable(0)]
		private string <destination>5__3; //Field offset: 0x78
		[Nullable(0)]
		private Stream <envelopeFile>5__4; //Field offset: 0x80
		[Nullable(0)]
		private Stream <>7__wrap4; //Field offset: 0x88
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x90

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HandleSuccessAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpTransportBase <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Envelope envelope; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<String> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SentryOptions _options; //Field offset: 0x10
	private readonly ISystemClock _clock; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private readonly Func<String, String> _getEnvironmentVariable; //Field offset: 0x20
	[Nullable(2)]
	private string _lastDiscardedSessionInitId; //Field offset: 0x28
	private string _typeName; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ConcurrentDictionary<RateLimitCategory, DateTimeOffset> <CategoryLimitResets>k__BackingField; //Field offset: 0x38

	internal ConcurrentDictionary<RateLimitCategory, DateTimeOffset> CategoryLimitResets
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	protected HttpTransportBase(SentryOptions options, Func<String, String> getEnvironmentVariable = null, ISystemClock clock = null) { }

	protected private override HttpRequestMessage CreateRequest(Envelope envelope) { }

	private void ExtractRateLimits(HttpHeaders responseHeaders) { }

	[CompilerGenerated]
	internal ConcurrentDictionary<RateLimitCategory, DateTimeOffset> get_CategoryLimitResets() { }

	private void HandleFailure(HttpResponseMessage response, Envelope envelope) { }

	[AsyncStateMachine(typeof(<HandleFailureAsync>d__21))]
	private Task HandleFailureAsync(HttpResponseMessage response, Envelope envelope, CancellationToken cancellationToken) { }

	protected void HandleResponse(HttpResponseMessage response, Envelope envelope) { }

	protected Task HandleResponseAsync(HttpResponseMessage response, Envelope envelope, CancellationToken cancellationToken) { }

	private void HandleSuccess(Envelope envelope) { }

	[AsyncStateMachine(typeof(<HandleSuccessAsync>d__18))]
	private Task HandleSuccessAsync(Envelope envelope, CancellationToken cancellationToken) { }

	private static bool HasJsonContent(HttpContent content) { }

	private void IncrementDiscardsForHttpFailure(HttpStatusCode responseStatusCode, Envelope envelope) { }

	private void LogEnvelopeSent(Envelope envelope, string payload = null) { }

	private void LogFailure(JsonElement responseJson, HttpStatusCode responseStatusCode, Nullable<SentryId> eventId) { }

	private void LogFailure(string responseString, HttpStatusCode responseStatusCode, Nullable<SentryId> eventId) { }

	protected private Envelope ProcessEnvelope(Envelope envelope) { }

	private void ProcessEnvelopeItem(DateTimeOffset now, EnvelopeItem item, List<EnvelopeItem> items) { }

	protected Stream ReadStreamFromHttpContent(HttpContent content) { }

}

