namespace Grpc.Net.Client.Internal;

[DebuggerDisplay("{Channel}")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class HttpClientCallInvoker : CallInvoker
{
	[Nullable(0)]
	private static class Callbacks
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c<TRequest, TResponse> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal Task<Metadata> <.cctor>b__4_0(object state) { }

			internal Status <.cctor>b__4_1(object state) { }

			internal Metadata <.cctor>b__4_2(object state) { }

			internal void <.cctor>b__4_3(object state) { }

		}

		internal static readonly Func<Object, Task`1<Metadata>> GetResponseHeadersAsync; //Field offset: 0x0
		internal static readonly Func<Object, Status> GetStatus; //Field offset: 0x0
		internal static readonly Func<Object, Metadata> GetTrailers; //Field offset: 0x0
		internal static readonly Action<Object> Dispose; //Field offset: 0x0

		private static Callbacks`2() { }

	}

	[CompilerGenerated]
	private readonly GrpcChannel <Channel>k__BackingField; //Field offset: 0x10

	internal GrpcChannel Channel
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public HttpClientCallInvoker(GrpcChannel channel) { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public static GrpcCall<TRequest, TResponse> CreateGrpcCall(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options, int attempt, bool forceAsyncHttpResponse, object callWrapper) { }

	private static IGrpcCall<TRequest, TResponse> CreateRootGrpcCall(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options) { }

	[CompilerGenerated]
	internal GrpcChannel get_Channel() { }

	private void PrepareForDebugging(IGrpcCall<TRequest, TResponse> call, object callWrapper) { }

}

