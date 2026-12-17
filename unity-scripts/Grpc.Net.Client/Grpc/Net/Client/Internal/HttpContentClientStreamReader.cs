using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

[DebuggerTypeProxy(typeof(HttpContentClientStreamReader<, >.HttpContentClientStreamReaderDebugView))]
[DebuggerDisplay("{DebuggerToString(),nq}")]
internal sealed class HttpContentClientStreamReader<TRequest, TResponse> where TRequest : class where TResponse : class
{
	private sealed class HttpContentClientStreamReaderDebugView
	{
	}

	public TaskCompletionSource<(HttpResponseMessage, Status?)> HttpResponseTcs { get; }

	public void Dispose()
	{
	}
}
