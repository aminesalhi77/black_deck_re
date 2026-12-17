namespace BlackDeck;

[NullableContext(1)]
public interface IChatMessageInitiator : IBaseChatMessage
{

	public NetworkChatMessageContentInitiator ContentInitiator
	{
		 get { } //Length: 0
	}

	public NetworkChatMessageContentInitiator get_ContentInitiator() { }

}

