using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Grpc.Core;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(AsyncUnaryCall<>.AsyncUnaryCallDebugView))]
public sealed class AsyncUnaryCall<TResponse> : IDisposable where TResponse : notnull
{
	private sealed class AsyncUnaryCallDebugView
	{
	}

	private readonly Task<TResponse> responseAsync;

	private readonly AsyncCallState callState;

	public Task<TResponse> ResponseAsync => null;

	public AsyncUnaryCall(Task<TResponse> responseAsync, Func<object, Task<Metadata>> responseHeadersAsync, Func<object, Status> getStatusFunc, Func<object, Metadata> getTrailersFunc, Action<object> disposeAction, object state)
	{
	}

	public TaskAwaiter<TResponse> GetAwaiter()
	{
		return default;
	}

	public void Dispose()
	{
	}
}
