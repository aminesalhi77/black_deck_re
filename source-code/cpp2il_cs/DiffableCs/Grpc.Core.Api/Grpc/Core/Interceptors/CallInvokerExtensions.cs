namespace Grpc.Core.Interceptors;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class CallInvokerExtensions
{

	[Extension]
	public static CallInvoker Intercept(CallInvoker invoker, Interceptor interceptor) { }

}

