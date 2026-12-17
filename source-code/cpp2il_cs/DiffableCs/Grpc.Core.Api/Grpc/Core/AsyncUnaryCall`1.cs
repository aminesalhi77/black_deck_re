namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(AsyncUnaryCallDebugView))]
[Nullable(0)]
[NullableContext(1)]
public sealed class AsyncUnaryCall : IDisposable
{
	[Nullable(0)]
	[NullableContext(2)]
	private sealed class AsyncUnaryCallDebugView
	{

	}

	private readonly Task<TResponse> responseAsync; //Field offset: 0x0
	private readonly AsyncCallState callState; //Field offset: 0x0

	public Task<TResponse> ResponseAsync
	{
		 get { } //Length: 8
	}

	public AsyncUnaryCall`1(Task<TResponse> responseAsync, Func<Object, Task`1<Metadata>> responseHeadersAsync, Func<Object, Status> getStatusFunc, Func<Object, Metadata> getTrailersFunc, Action<Object> disposeAction, object state) { }

	public override void Dispose() { }

	public Task<TResponse> get_ResponseAsync() { }

	public TaskAwaiter<TResponse> GetAwaiter() { }

}

