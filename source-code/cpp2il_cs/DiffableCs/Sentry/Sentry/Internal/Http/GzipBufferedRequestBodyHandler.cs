namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class GzipBufferedRequestBodyHandler : DelegatingHandler
{
	[CompilerGenerated]
	private struct <SendAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<HttpResponseMessage> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpRequestMessage request; //Field offset: 0x20
		[Nullable(0)]
		public GzipBufferedRequestBodyHandler <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private MemoryStream <memoryStream>5__2; //Field offset: 0x38
		[Nullable(0)]
		private GZipStream <>7__wrap2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<HttpResponseMessage> <>u__2; //Field offset: 0x58

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	public class BufferedStreamContent : StreamContent
	{
		[CompilerGenerated]
		private readonly long <ContentLength>k__BackingField; //Field offset: 0x58

		internal long ContentLength
		{
			[CompilerGenerated]
			internal get { } //Length: 8
		}

		[NullableContext(1)]
		public BufferedStreamContent(Stream stream, long contentLength, HttpContentHeaders headers) { }

		[CompilerGenerated]
		internal long get_ContentLength() { }

		protected virtual bool TryComputeLength(out long length) { }

	}

	private readonly CompressionLevel _compressionLevel; //Field offset: 0x20

	public GzipBufferedRequestBodyHandler(HttpMessageHandler innerHandler, CompressionLevel compressionLevel) { }

	[CompilerGenerated]
	[DebuggerHidden]
	[NullableContext(0)]
	private Task<HttpResponseMessage> <>n__0(HttpRequestMessage request, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<SendAsync>d__3))]
	protected virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

}

