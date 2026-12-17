namespace Grpc.Core;

[DebuggerDisplay("{ServiceNameDebuggerToString(),nq}{CallInvoker}")]
[DebuggerTypeProxy(typeof(ClientBaseDebugType))]
[Nullable(0)]
[NullableContext(1)]
public abstract class ClientBase
{
	[Nullable(0)]
	private class ClientBaseConfiguration
	{
		[Nullable(0)]
		[NullableContext(2)]
		public struct ClientBaseConfigurationInfo
		{
			internal readonly string Host; //Field offset: 0x0
			internal readonly CallOptions CallOptions; //Field offset: 0x8

			internal ClientBaseConfigurationInfo(string host, CallOptions callOptions) { }

		}

		[Nullable(0)]
		private sealed class ClientBaseConfigurationInterceptor : Interceptor
		{
			[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
			private readonly Func<IMethod, String, CallOptions, ClientBaseConfigurationInfo> interceptor; //Field offset: 0x10

			public ClientBaseConfigurationInterceptor(Func<IMethod, String, CallOptions, ClientBaseConfigurationInfo> interceptor) { }

			public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation) { }

			public virtual TResponse BlockingUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, BlockingUnaryCallContinuation<TRequest, TResponse> continuation) { }

			private ClientInterceptorContext<TRequest, TResponse> GetNewContext(ClientInterceptorContext<TRequest, TResponse> context) { }

		}

		private readonly CallInvoker undecoratedCallInvoker; //Field offset: 0x10
		[Nullable(2)]
		private readonly string host; //Field offset: 0x18

		internal ClientBaseConfiguration(CallInvoker undecoratedCallInvoker, string host) { }

		[CompilerGenerated]
		private ClientBaseConfigurationInfo <CreateDecoratedCallInvoker>b__5_0(IMethod method, string host, CallOptions options) { }

		internal CallInvoker CreateDecoratedCallInvoker() { }

	}

	[Nullable(0)]
	public sealed class ClientBaseDebugType
	{

	}

	private readonly ClientBaseConfiguration configuration; //Field offset: 0x10
	private readonly CallInvoker callInvoker; //Field offset: 0x18

	protected CallInvoker CallInvoker
	{
		 get { } //Length: 8
	}

	protected ClientBase() { }

	protected ClientBase(ClientBaseConfiguration configuration) { }

	public ClientBase(ChannelBase channel) { }

	public ClientBase(CallInvoker callInvoker) { }

	protected CallInvoker get_CallInvoker() { }

}

