namespace Grpc.Core.Interceptors;

[Nullable(0)]
[NullableContext(1)]
public abstract class Interceptor
{
	[NullableContext(0)]
	internal sealed class AsyncUnaryCallContinuation : MulticastDelegate
	{

		public AsyncUnaryCallContinuation`2(object object, IntPtr method) { }

		[NullableContext(1)]
		public override AsyncUnaryCall<TResponse> Invoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context) { }

	}

	[NullableContext(0)]
	internal sealed class BlockingUnaryCallContinuation : MulticastDelegate
	{

		public BlockingUnaryCallContinuation`2(object object, IntPtr method) { }

		[NullableContext(1)]
		public override TResponse Invoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context) { }

	}


	protected Interceptor() { }

	public override AsyncUnaryCall<TResponse> AsyncUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation) { }

	public override TResponse BlockingUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, BlockingUnaryCallContinuation<TRequest, TResponse> continuation) { }

}

