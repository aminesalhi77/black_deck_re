namespace BlackDeck;

[NullableContext(1)]
public interface INetworkEventReceivedChannelPresence : IEventBase
{

	public IChannelPresenceEvent Presence
	{
		 get { } //Length: 0
	}

	public IChannelPresenceEvent get_Presence() { }

}

