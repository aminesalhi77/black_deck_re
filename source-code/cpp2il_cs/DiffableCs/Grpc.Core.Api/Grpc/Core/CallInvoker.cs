namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class CallInvoker
{

	protected CallInvoker() { }

	public abstract AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public abstract TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

