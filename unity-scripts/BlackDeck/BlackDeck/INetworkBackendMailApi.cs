using System.Collections.Generic;
using BlackDeck.Network;

namespace BlackDeck;

public interface INetworkBackendMailApi
{
	NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context);

	NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<string> mailIds, NetworkContext context);
}
