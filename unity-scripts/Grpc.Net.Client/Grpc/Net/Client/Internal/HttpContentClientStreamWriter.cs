using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Grpc.Net.Client.Internal;

[DebuggerTypeProxy(typeof(HttpContentClientStreamWriter<, >.HttpContentClientStreamWriterDebugView))]
[DebuggerDisplay("{DebuggerToString(),nq}")]
internal sealed class HttpContentClientStreamWriter<TRequest, TResponse> : ClientStreamWriterBase<TRequest> where TRequest : class where TResponse : class
{
	private sealed class HttpContentClientStreamWriterDebugView
	{
	}

	public TaskCompletionSource<Stream> WriteStreamTcs { get; }

	public TaskCompletionSource<bool> CompleteTcs { get; }
}
