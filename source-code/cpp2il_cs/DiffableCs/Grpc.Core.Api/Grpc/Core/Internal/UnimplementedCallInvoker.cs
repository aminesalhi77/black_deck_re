namespace Grpc.Core.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class UnimplementedCallInvoker : CallInvoker
{

	public UnimplementedCallInvoker() { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

