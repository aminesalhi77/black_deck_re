namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal class ResponseContext
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Object> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <.ctor>b__9_0(object state) { }

	}

	[CompilerGenerated]
	private struct <GetResponseAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<HttpResponseMessage> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ResponseContext <>4__this; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	public static class Http2ErrorCode
	{

		[NullableContext(1)]
		public static string ToName(uint code) { }

	}

	private readonly RequestContext _requestContext; //Field offset: 0x10
	private readonly Pipe _pipe; //Field offset: 0x18
	private readonly TaskCompletionSource<HttpResponseMessage> _responseTask; //Field offset: 0x20
	private readonly HttpResponseMessage _message; //Field offset: 0x28
	private readonly CancellationToken _cancellationToken; //Field offset: 0x30
	private readonly CancellationTokenRegistration _tokenRegistration; //Field offset: 0x38
	private readonly object _writeLock; //Field offset: 0x50
	private bool _completed; //Field offset: 0x58
	[Nullable(2)]
	private Task<FlushResult> _latestFlushTask; //Field offset: 0x60

	internal ResponseContext(HttpRequestMessage requestMessage, RequestContext requestContext, PipeOptions pipeOptions, CancellationToken cancellationToken) { }

	public void Cancel() { }

	public void Complete() { }

	public void CompleteAsFailed(string errorMessage, uint h2ErrorCode) { }

	[AsyncStateMachine(typeof(<GetResponseAsync>d__18))]
	public Task<HttpResponseMessage> GetResponseAsync() { }

	[NullableContext(0)]
	public void SetHeader(ReadOnlySpan<Byte> nameBytes, ReadOnlySpan<Byte> valueBytes) { }

	public void SetStatusCode(int statusCode) { }

	[NullableContext(0)]
	public void SetTrailer(ReadOnlySpan<Byte> nameBytes, ReadOnlySpan<Byte> valueBytes) { }

	internal void SetVersion(YahaHttpVersion version) { }

	private void WaitForLatestFlush() { }

	[NullableContext(0)]
	public ValueTask<FlushResult> WriteAsync(ReadOnlySpan<Byte> data) { }

}

