namespace Grpc.Core;

public sealed class AsyncAuthInterceptor : MulticastDelegate
{

	public AsyncAuthInterceptor(object object, IntPtr method) { }

	[NullableContext(1)]
	public override Task Invoke(AuthInterceptorContext context, Metadata metadata) { }

}

