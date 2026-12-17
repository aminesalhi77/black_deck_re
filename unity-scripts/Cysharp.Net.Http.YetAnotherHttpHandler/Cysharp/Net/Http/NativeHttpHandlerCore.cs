using System;
using System.IO.Pipelines;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using AOT;

namespace Cysharp.Net.Http;

internal class NativeHttpHandlerCore : IDisposable
{
	private static int _requestSequence;

	private static int _instanceId;

	private readonly YahaContextSafeHandle _handle;

	private GCHandle? _onVerifyServerCertificateHandle;

	private bool _disposed;

	private PipeOptions? _responsePipeOptions;

	private static readonly NativeMethods.yaha_init_context_on_status_code_and_headers_receive_delegate OnStatusCodeAndHeaderReceiveCallback;

	private static readonly NativeMethods.yaha_init_context_on_receive_delegate OnReceiveCallback;

	private static readonly NativeMethods.yaha_init_context_on_complete_delegate OnCompleteCallback;

	private static readonly NativeMethods.yaha_client_config_set_server_certificate_verification_handler_handler_delegate OnServerCertificateVerificationCallback;

	public NativeHttpHandlerCore(NativeClientSettings settings)
	{
	}

	private unsafe void Initialize(YahaNativeContext* ctx, NativeClientSettings settings)
	{
	}

	public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	private RequestContext Send(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	private RequestContext UnsafeSend(YahaContextSafeHandle ctxHandle, YahaRequestContextSafeHandle reqCtxHandle, int requestSequence, HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	private unsafe static void SetRequestHeaders(HttpHeaders headers, YahaNativeContext* ctx, YahaNativeRequestContext* reqCtx)
	{
	}

	[MonoPInvokeCallback(typeof(NativeMethods.yaha_init_context_on_status_code_and_headers_receive_delegate))]
	private static void OnStatusCodeAndHeaderReceive(int reqSeq, IntPtr state, int statusCode, YahaHttpVersion version)
	{
	}

	[MonoPInvokeCallback(typeof(NativeMethods.yaha_client_config_set_server_certificate_verification_handler_handler_delegate))]
	private unsafe static bool OnServerCertificateVerification(IntPtr callbackState, byte* serverNamePtr, UIntPtr serverNameLength, byte* certificateDerPtr, UIntPtr certificateDerLength, ulong now)
	{
		return false;
	}

	[MonoPInvokeCallback(typeof(NativeMethods.yaha_init_context_on_receive_delegate))]
	private unsafe static void OnReceive(int reqSeq, IntPtr state, UIntPtr length, byte* buf, nuint taskHandle)
	{
	}

	private static void CompleteTask(nuint taskHandle, string? error = null)
	{
	}

	[MonoPInvokeCallback(typeof(NativeMethods.yaha_init_context_on_complete_delegate))]
	private static void OnComplete(int reqSeq, IntPtr state, CompletionReason reason, uint h2ErrorCode)
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
