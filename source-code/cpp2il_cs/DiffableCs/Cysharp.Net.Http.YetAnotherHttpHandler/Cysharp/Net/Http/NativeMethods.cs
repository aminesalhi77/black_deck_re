namespace Cysharp.Net.Http;

internal static class NativeMethods
{
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class yaha_client_config_set_server_certificate_verification_handler_handler_delegate : MulticastDelegate
	{

		public yaha_client_config_set_server_certificate_verification_handler_handler_delegate(object object, IntPtr method) { }

		public override bool Invoke(IntPtr state, Byte* server_name, UIntPtr server_name_len, Byte* certificate_der, UIntPtr certificate_der_len, ulong now) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class yaha_init_context_on_complete_delegate : MulticastDelegate
	{

		public yaha_init_context_on_complete_delegate(object object, IntPtr method) { }

		public override void Invoke(int req_seq, IntPtr state, CompletionReason reason, uint h2_error_code) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class yaha_init_context_on_receive_delegate : MulticastDelegate
	{

		public yaha_init_context_on_receive_delegate(object object, IntPtr method) { }

		public override void Invoke(int req_seq, IntPtr state, UIntPtr length, Byte* buf, UIntPtr task_handle) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class yaha_init_context_on_status_code_and_headers_receive_delegate : MulticastDelegate
	{

		public yaha_init_context_on_status_code_and_headers_receive_delegate(object object, IntPtr method) { }

		public override void Invoke(int req_seq, IntPtr state, int status_code, YahaHttpVersion version) { }

	}


	public static void yaha_build_client(YahaNativeContext* ctx) { }

	public static UIntPtr yaha_client_config_add_client_auth_certificates(YahaNativeContext* ctx, StringBuffer* auth_certs) { }

	public static UIntPtr yaha_client_config_add_client_auth_key(YahaNativeContext* ctx, StringBuffer* auth_key) { }

	public static void yaha_client_config_add_override_server_name(YahaNativeContext* ctx, StringBuffer* override_server_name) { }

	public static UIntPtr yaha_client_config_add_root_certificates(YahaNativeContext* ctx, StringBuffer* root_certs) { }

	public static void yaha_client_config_connect_timeout(YahaNativeContext* ctx, ulong timeout_milliseconds) { }

	public static void yaha_client_config_http2_adaptive_window(YahaNativeContext* ctx, bool val) { }

	public static void yaha_client_config_http2_initial_connection_window_size(YahaNativeContext* ctx, uint val) { }

	public static void yaha_client_config_http2_initial_max_send_streams(YahaNativeContext* ctx, UIntPtr initial) { }

	public static void yaha_client_config_http2_initial_stream_window_size(YahaNativeContext* ctx, uint val) { }

	public static void yaha_client_config_http2_keep_alive_interval(YahaNativeContext* ctx, ulong interval_milliseconds) { }

	public static void yaha_client_config_http2_keep_alive_timeout(YahaNativeContext* ctx, ulong timeout_milliseconds) { }

	public static void yaha_client_config_http2_keep_alive_while_idle(YahaNativeContext* ctx, bool val) { }

	public static void yaha_client_config_http2_max_concurrent_reset_streams(YahaNativeContext* ctx, UIntPtr max) { }

	public static void yaha_client_config_http2_max_frame_size(YahaNativeContext* ctx, uint val) { }

	public static void yaha_client_config_http2_max_send_buf_size(YahaNativeContext* ctx, UIntPtr max) { }

	public static void yaha_client_config_http2_only(YahaNativeContext* ctx, bool val) { }

	public static void yaha_client_config_pool_idle_timeout(YahaNativeContext* ctx, ulong val_milliseconds) { }

	public static void yaha_client_config_pool_max_idle_per_host(YahaNativeContext* ctx, UIntPtr max_idle) { }

	public static void yaha_client_config_set_server_certificate_verification_handler(YahaNativeContext* ctx, yaha_client_config_set_server_certificate_verification_handler_handler_delegate handler, IntPtr callback_state) { }

	public static void yaha_client_config_skip_certificate_verification(YahaNativeContext* ctx, bool val) { }

	public static void yaha_client_config_unix_domain_socket_path(YahaNativeContext* ctx, StringBuffer* uds_path) { }

	public static void yaha_complete_task(UIntPtr task_handle, StringBuffer* error) { }

	public static void yaha_dispose_context(YahaNativeContext* ctx) { }

	public static void yaha_dispose_runtime(YahaNativeRuntimeContext* ctx) { }

	public static void yaha_free_byte_buffer(ByteBuffer* s) { }

	public static ByteBuffer* yaha_get_last_error(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static YahaNativeContext* yaha_init_context(YahaNativeRuntimeContext* runtime_ctx, yaha_init_context_on_status_code_and_headers_receive_delegate on_status_code_and_headers_receive, yaha_init_context_on_receive_delegate on_receive, yaha_init_context_on_complete_delegate on_complete) { }

	public static YahaNativeRuntimeContext* yaha_init_runtime(int worker_threads) { }

	public static void yaha_request_abort(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static bool yaha_request_begin(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, IntPtr state) { }

	public static bool yaha_request_complete_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static bool yaha_request_destroy(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static YahaNativeRequestContext* yaha_request_new(YahaNativeContext* ctx, int seq) { }

	public static ByteBuffer* yaha_request_response_get_header_key(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index) { }

	public static ByteBuffer* yaha_request_response_get_header_value(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index) { }

	public static int yaha_request_response_get_headers_count(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static int yaha_request_response_get_trailers_count(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx) { }

	public static ByteBuffer* yaha_request_response_get_trailers_key(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index) { }

	public static ByteBuffer* yaha_request_response_get_trailers_value(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, int index) { }

	public static bool yaha_request_set_has_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, bool value) { }

	public static bool yaha_request_set_header(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* key, StringBuffer* value) { }

	public static bool yaha_request_set_method(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* value) { }

	public static bool yaha_request_set_uri(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, StringBuffer* value) { }

	public static WriteResult yaha_request_write_body(YahaNativeContext* ctx, YahaNativeRequestContext* req_ctx, Byte* buf, UIntPtr len) { }

}

