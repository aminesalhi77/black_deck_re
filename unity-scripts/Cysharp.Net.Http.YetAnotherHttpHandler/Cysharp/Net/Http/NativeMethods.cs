using System;
using System.Runtime.InteropServices;

namespace Cysharp.Net.Http;

internal static class NativeMethods
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void yaha_init_context_on_status_code_and_headers_receive_delegate(int req_seq, nint state, int status_code, YahaHttpVersion version);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public unsafe delegate void yaha_init_context_on_receive_delegate(int req_seq, nint state, nuint length, byte* buf, nuint task_handle);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void yaha_init_context_on_complete_delegate(int req_seq, nint state, CompletionReason reason, uint h2_error_code);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public unsafe delegate bool yaha_client_config_set_server_certificate_verification_handler_handler_delegate(nint state, byte* server_name, nuint server_name_len, byte* certificate_der, nuint certificate_der_len, ulong now);

	[PreserveSig]
	public unsafe static extern ByteBuffer* yaha_get_last_error(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern void yaha_free_byte_buffer(ByteBuffer* s);

	[PreserveSig]
	public unsafe static extern YahaNativeRuntimeContext* yaha_init_runtime(int worker_threads);

	[PreserveSig]
	public unsafe static extern void yaha_dispose_runtime(YahaNativeRuntimeContext* ctx);

	[PreserveSig]
	public unsafe static extern YahaNativeContext* yaha_init_context(YahaNativeRuntimeContext* runtime_ctx, yaha_init_context_on_status_code_and_headers_receive_delegate on_status_code_and_headers_receive, yaha_init_context_on_receive_delegate on_receive, yaha_init_context_on_complete_delegate on_complete);

	[PreserveSig]
	public unsafe static extern void yaha_dispose_context(YahaNativeContext* ctx);

	[PreserveSig]
	public unsafe static extern UIntPtr yaha_client_config_add_root_certificates(YahaNativeContext* ctx, StringBuffer* root_certs);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_add_override_server_name(YahaNativeContext* ctx, StringBuffer* override_server_name);

	[PreserveSig]
	public unsafe static extern UIntPtr yaha_client_config_add_client_auth_certificates(YahaNativeContext* ctx, StringBuffer* auth_certs);

	[PreserveSig]
	public unsafe static extern UIntPtr yaha_client_config_add_client_auth_key(YahaNativeContext* ctx, StringBuffer* auth_key);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_skip_certificate_verification(YahaNativeContext* ctx, bool val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_set_server_certificate_verification_handler(YahaNativeContext* ctx, yaha_client_config_set_server_certificate_verification_handler_handler_delegate handler, nint callback_state);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_pool_idle_timeout(YahaNativeContext* ctx, ulong val_milliseconds);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_pool_max_idle_per_host(YahaNativeContext* ctx, nuint max_idle);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_only(YahaNativeContext* ctx, bool val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_initial_stream_window_size(YahaNativeContext* ctx, uint val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_initial_connection_window_size(YahaNativeContext* ctx, uint val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_adaptive_window(YahaNativeContext* ctx, bool val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_max_frame_size(YahaNativeContext* ctx, uint val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_keep_alive_interval(YahaNativeContext* ctx, ulong interval_milliseconds);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_keep_alive_timeout(YahaNativeContext* ctx, ulong timeout_milliseconds);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_keep_alive_while_idle(YahaNativeContext* ctx, bool val);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_connect_timeout(YahaNativeContext* ctx, ulong timeout_milliseconds);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_max_concurrent_reset_streams(YahaNativeContext* ctx, nuint max);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_max_send_buf_size(YahaNativeContext* ctx, nuint max);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_http2_initial_max_send_streams(YahaNativeContext* ctx, nuint initial);

	[PreserveSig]
	public unsafe static extern void yaha_client_config_unix_domain_socket_path(YahaNativeContext* ctx, StringBuffer* uds_path);

	[PreserveSig]
	public unsafe static extern void yaha_build_client(YahaNativeContext* ctx);

	[PreserveSig]
	public unsafe static extern YahaNativeRequestContext* yaha_request_new(YahaNativeContext* ctx, int seq);

	[PreserveSig]
	public unsafe static extern bool yaha_request_set_method(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* value);

	[PreserveSig]
	public unsafe static extern bool yaha_request_set_has_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, bool value);

	[PreserveSig]
	public unsafe static extern bool yaha_request_set_uri(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* value);

	[PreserveSig]
	public unsafe static extern bool yaha_request_set_header(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* key, StringBuffer* value);

	[PreserveSig]
	public unsafe static extern bool yaha_request_begin(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, nint state);

	[PreserveSig]
	public unsafe static extern void yaha_request_abort(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern WriteResult yaha_request_write_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, byte* buf, nuint len);

	[PreserveSig]
	public unsafe static extern bool yaha_request_complete_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern int yaha_request_response_get_headers_count(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern ByteBuffer* yaha_request_response_get_header_key(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index);

	[PreserveSig]
	public unsafe static extern ByteBuffer* yaha_request_response_get_header_value(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index);

	[PreserveSig]
	public unsafe static extern int yaha_request_response_get_trailers_count(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern ByteBuffer* yaha_request_response_get_trailers_key(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index);

	[PreserveSig]
	public unsafe static extern ByteBuffer* yaha_request_response_get_trailers_value(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index);

	[PreserveSig]
	public unsafe static extern bool yaha_request_destroy(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx);

	[PreserveSig]
	public unsafe static extern void yaha_complete_task(nuint task_handle, StringBuffer* error);
}
