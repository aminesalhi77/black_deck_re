namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class GzipRequestBodyHandler : DelegatingHandler
{
	[Nullable(0)]
	public class GzipContent : HttpContent
	{
		[CompilerGenerated]
		private struct <SerializeToStreamAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public Stream stream; //Field offset: 0x20
			[Nullable(0)]
			public GzipContent <>4__this; //Field offset: 0x28
			[Nullable(0)]
			private GZipStream <>7__wrap1; //Field offset: 0x30
			private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly HttpContent _content; //Field offset: 0x30
		private readonly CompressionLevel _compressionLevel; //Field offset: 0x38

		public GzipContent(HttpContent content, CompressionLevel compressionLevel) { }

		[AsyncStateMachine(typeof(<SerializeToStreamAsync>d__4))]
		protected virtual Task SerializeToStreamAsync(Stream stream, TransportContext context) { }

		protected virtual bool TryComputeLength(out long length) { }

	}

	private readonly CompressionLevel _compressionLevel; //Field offset: 0x20

	public GzipRequestBodyHandler(HttpMessageHandler innerHandler, CompressionLevel compressionLevel) { }

	protected virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

}

