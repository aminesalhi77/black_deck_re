namespace BlackDeck;

[NullableContext(1)]
public interface IChatMessageTransfer : IBaseChatMessage
{

	public NetworkChatMessageContentTransfer ContentTransfer
	{
		 get { } //Length: 0
	}

	public NetworkChatMessageContentTransfer get_ContentTransfer() { }

}

