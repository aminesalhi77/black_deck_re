namespace BlackDeck;

[NullableContext(1)]
public interface INetworkEventReceivedChannelMessage : IEventBase
{

	public IApiChannelMessage Message
	{
		 get { } //Length: 0
	}

	public IApiChannelMessage get_Message() { }

}

