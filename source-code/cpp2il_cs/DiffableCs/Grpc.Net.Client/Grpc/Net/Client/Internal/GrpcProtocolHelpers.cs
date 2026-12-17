namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class GrpcProtocolHelpers
{
	[CompilerGenerated]
	private struct <ReadCredentialMetadata>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CallCredentials credentials; //Field offset: 0x20
		[Nullable(0)]
		public DefaultCallCredentialsConfigurator configurator; //Field offset: 0x28
		[Nullable(0)]
		public GrpcChannel channel; //Field offset: 0x30
		[Nullable(0)]
		public IMethod method; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		[Nullable(0)]
		public HttpRequestMessage message; //Field offset: 0x48
		[Nullable(0)]
		private Metadata <metadata>5__2; //Field offset: 0x50
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<CallCredentials> <>7__wrap2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[CompilerGenerated]
	internal static StatusCode <ResolveRpcExceptionStatusCode>g__MapHttp2ErrorCodeToStatus|19_1(long protocolError) { }

	[CompilerGenerated]
	internal static bool <ResolveRpcExceptionStatusCode>g__TryGetProtocol|19_0(string message, out long protocolError) { }

	[CompilerGenerated]
	internal static long <TimeoutRoundUpToThreeSignificantFigures>g__RoundUp|4_0(long x, long divisor) { }

	public static void AddHeader(HttpRequestHeaders headers, Entry entry) { }

	public static Metadata BuildMetadata(HttpHeaders responseHeaders) { }

	[NullableContext(2)]
	internal static bool CanWriteCompressed(WriteOptions writeOptions) { }

	internal static AuthInterceptorContext CreateAuthInterceptorContext(Uri baseAddress, IMethod method, CancellationToken cancellationToken) { }

	public static Status CreateStatusFromException(string summary, Exception ex, Nullable<StatusCode> statusCode = null) { }

	public static string EncodeTimeout(long timeout) { }

	private static string EncodeTimeoutMilliseconds(long x) { }

	private static string EncodeTimeoutSeconds(long sec) { }

	private static string FormatTimeout(long value, char ext) { }

	internal static string GetGrpcEncoding(HttpResponseMessage response) { }

	[NullableContext(2)]
	public static string GetHeaderValue(HttpHeaders headers, string name, bool first = false) { }

	internal static string GetMessageAcceptEncoding(Dictionary<String, ICompressionProvider> compressionProviders) { }

	internal static string GetRequestEncoding(HttpRequestHeaders headers) { }

	public static Status GetResponseStatus(HttpResponseMessage httpResponse, bool isBrowser, bool isWinHttp) { }

	public static Byte[] ParseBinaryHeader(string base64) { }

	[AsyncStateMachine(typeof(<ReadCredentialMetadata>d__14))]
	internal static Task ReadCredentialMetadata(DefaultCallCredentialsConfigurator configurator, GrpcChannel channel, HttpRequestMessage message, IMethod method, CallCredentials credentials, CancellationToken cancellationToken) { }

	public static StatusCode ResolveRpcExceptionStatusCode(Exception ex) { }

	internal static bool ShouldSkipHeader(string name) { }

	private static long TimeoutRoundUpToThreeSignificantFigures(long x) { }

	public static bool TryGetStatusCore(HttpHeaders headers, out Nullable<Status>& status) { }

}

