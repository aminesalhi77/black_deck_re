namespace BlackDeck;

[NullableContext(1)]
public interface INetworkBackendMailApi
{

	public NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context) { }

	public NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<String> mailIds, NetworkContext context) { }

}

