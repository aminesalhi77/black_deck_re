namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal class NativeHttpHandlerCore : IDisposable
{
	[CompilerGenerated]
	private struct <<SendAsync>g__SendBodyAsync|12_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpContent requestContent; //Field offset: 0x20
		[Nullable(0)]
		public PipeWriter writer; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		private ConfiguredValueTaskAwaiter <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static WaitCallback <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <OnComplete>b__20_0(object r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public int reqSeq; //Field offset: 0x10
		public IntPtr state; //Field offset: 0x18
		[NativeInteger]
		public UIntPtr taskHandle; //Field offset: 0x20
		[Nullable(0)]
		public ValueTaskAwaiter<FlushResult> awaiter; //Field offset: 0x28

		public <>c__DisplayClass18_0() { }

		internal void <OnReceive>b__0() { }

	}

	private static int _requestSequence; //Field offset: 0x0
	private static int _instanceId; //Field offset: 0x4
	private static readonly yaha_init_context_on_status_code_and_headers_receive_delegate OnStatusCodeAndHeaderReceiveCallback; //Field offset: 0x8
	private static readonly yaha_init_context_on_receive_delegate OnReceiveCallback; //Field offset: 0x10
	private static readonly yaha_init_context_on_complete_delegate OnCompleteCallback; //Field offset: 0x18
	private static readonly yaha_client_config_set_server_certificate_verification_handler_handler_delegate OnServerCertificateVerificationCallback; //Field offset: 0x20
	private readonly YahaContextSafeHandle _handle; //Field offset: 0x10
	private Nullable<GCHandle> _onVerifyServerCertificateHandle; //Field offset: 0x18
	private bool _disposed; //Field offset: 0x28
	[Nullable(2)]
	private PipeOptions _responsePipeOptions; //Field offset: 0x30

	private static NativeHttpHandlerCore() { }

	public NativeHttpHandlerCore(NativeClientSettings settings) { }

	[AsyncStateMachine(typeof(<<SendAsync>g__SendBodyAsync|12_0>d))]
	[CompilerGenerated]
	internal static Task <SendAsync>g__SendBodyAsync|12_0(HttpContent requestContent, PipeWriter writer, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	private static void CompleteTask(UIntPtr taskHandle, string error = null) { }

	public override void Dispose() { }

	private void Dispose(bool disposing) { }

	[NullableContext(0)]
	private void Initialize(YahaNativeContext* ctx, NativeClientSettings settings) { }

	[MonoPInvokeCallback(typeof(yaha_init_context_on_complete_delegate))]
	private static void OnComplete(int reqSeq, IntPtr state, CompletionReason reason, uint h2ErrorCode) { }

	[MonoPInvokeCallback(typeof(yaha_init_context_on_receive_delegate))]
	[NullableContext(0)]
	private static void OnReceive(int reqSeq, IntPtr state, UIntPtr length, Byte* buf, UIntPtr taskHandle) { }

	[MonoPInvokeCallback(typeof(yaha_client_config_set_server_certificate_verification_handler_handler_delegate))]
	[NullableContext(0)]
	private static bool OnServerCertificateVerification(IntPtr callbackState, Byte* serverNamePtr, UIntPtr serverNameLength, Byte* certificateDerPtr, UIntPtr certificateDerLength, ulong now) { }

	[MonoPInvokeCallback(typeof(yaha_init_context_on_status_code_and_headers_receive_delegate))]
	private static void OnStatusCodeAndHeaderReceive(int reqSeq, IntPtr state, int statusCode, YahaHttpVersion version) { }

	private RequestContext Send(HttpRequestMessage request, CancellationToken cancellationToken) { }

	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

	[NullableContext(0)]
	private static void SetRequestHeaders(HttpHeaders headers, YahaNativeContext* ctx, YahaNativeRequestContext* reqCtx) { }

	private RequestContext UnsafeSend(YahaContextSafeHandle ctxHandle, YahaRequestContextSafeHandle reqCtxHandle, int requestSequence, HttpRequestMessage request, CancellationToken cancellationToken) { }

}

