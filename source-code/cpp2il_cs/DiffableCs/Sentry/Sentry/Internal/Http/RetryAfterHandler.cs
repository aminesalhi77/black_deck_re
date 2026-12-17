namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class RetryAfterHandler : DelegatingHandler
{
	[CompilerGenerated]
	private struct <SendAsync>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<HttpResponseMessage> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public RetryAfterHandler <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal static readonly TimeSpan DefaultRetryAfterDelay; //Field offset: 0x0
	private readonly ISystemClock _clock; //Field offset: 0x20
	private long _retryAfterUtcTicks; //Field offset: 0x28

	private static RetryAfterHandler() { }

	public RetryAfterHandler(HttpMessageHandler innerHandler) { }

	internal RetryAfterHandler(HttpMessageHandler innerHandler, ISystemClock clock) { }

	[CompilerGenerated]
	[DebuggerHidden]
	[NullableContext(0)]
	private Task<HttpResponseMessage> <>n__0(HttpRequestMessage request, CancellationToken cancellationToken) { }

	private DateTimeOffset GetRetryAfterTimestamp(HttpResponseMessage response) { }

	[AsyncStateMachine(typeof(<SendAsync>d__8))]
	protected virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

}

