using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nakama;

public interface ISocketAdapter
{
	bool IsConnected { get; }

	bool IsConnecting { get; }

	event Action Connected;

	event Action Closed;

	event Action<Exception> ReceivedError;

	event Action<ArraySegment<byte>> Received;

	Task CloseAsync();

	Task ConnectAsync(Uri uri, int timeout);

	Task SendAsync(ArraySegment<byte> buffer, bool reliable = true, CancellationToken canceller = default(CancellationToken));
}
