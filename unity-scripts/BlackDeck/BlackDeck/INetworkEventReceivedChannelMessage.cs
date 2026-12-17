using Nakama;

namespace BlackDeck;

public interface INetworkEventReceivedChannelMessage : IEventBase
{
	IApiChannelMessage Message { get; }
}
