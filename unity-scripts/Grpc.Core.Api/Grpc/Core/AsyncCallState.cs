using System;
using System.Threading.Tasks;

namespace Grpc.Core;

internal struct AsyncCallState
{
	private readonly object responseHeadersAsync = null;

	private readonly object getStatusFunc = null;

	private readonly object getTrailersFunc = null;

	private readonly object disposeAction = null;

	private readonly object? callbackState = null;

	internal AsyncCallState(Func<object, Task<Metadata>> responseHeadersAsync, Func<object, Status> getStatusFunc, Func<object, Metadata> getTrailersFunc, Action<object> disposeAction, object callbackState)
	{
	}

	internal void Dispose()
	{
	}
}
