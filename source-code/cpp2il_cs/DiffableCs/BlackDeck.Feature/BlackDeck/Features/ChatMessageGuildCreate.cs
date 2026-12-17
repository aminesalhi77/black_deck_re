namespace BlackDeck.Features;

public class ChatMessageGuildCreate : BaseChatMessage
{

	[NullableContext(1)]
	public ChatMessageGuildCreate(IApiChannelMessage message, NetworkChatMessage messageInfo) { }

}

