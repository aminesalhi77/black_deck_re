namespace BlackDeck;

[NullableContext(1)]
public interface IChatMessageGuildEdit : IBaseChatMessage
{

	public NetworkChatMessageContentGuildEdit ContentGuildEdit
	{
		 get { } //Length: 0
	}

	public NetworkChatMessageContentGuildEdit get_ContentGuildEdit() { }

}

