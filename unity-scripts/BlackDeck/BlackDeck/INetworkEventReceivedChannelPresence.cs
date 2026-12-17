using Nakama;

namespace BlackDeck;

public interface INetworkEventReceivedChannelPresence : IEventBase
{
	IChannelPresenceEvent Presence { get; }
}
