using Nakama;

namespace BlackDeck.Network;

public class NetworkEventReceivedChannelPresence : INetworkEventReceivedChannelPresence, IEventBase
{
	public IChannelPresenceEvent Presence { get; }

	public NetworkEventReceivedChannelPresence(IChannelPresenceEvent presence)
	{
	}
}
