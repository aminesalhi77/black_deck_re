namespace Grpc.Core.Interceptors;

[DebuggerDisplay("{invoker}")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class InterceptingCallInvoker : CallInvoker
{
	private readonly CallInvoker invoker; //Field offset: 0x10
	private readonly Interceptor interceptor; //Field offset: 0x18

	public InterceptingCallInvoker(CallInvoker invoker, Interceptor interceptor) { }

	[CompilerGenerated]
	private AsyncUnaryCall<TResponse> <AsyncUnaryCall>b__4_0(TRequest req, ClientInterceptorContext<TRequest, TResponse> ctx) { }

	[CompilerGenerated]
	private TResponse <BlockingUnaryCall>b__3_0(TRequest req, ClientInterceptorContext<TRequest, TResponse> ctx) { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

