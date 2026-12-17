using Nakama;

namespace BlackDeck.Network;

public class NetworkEventReceivedChannelMessage : INetworkEventReceivedChannelMessage, IEventBase
{
	public IApiChannelMessage Message { get; }

	public NetworkEventReceivedChannelMessage(IApiChannelMessage message)
	{
	}
}
