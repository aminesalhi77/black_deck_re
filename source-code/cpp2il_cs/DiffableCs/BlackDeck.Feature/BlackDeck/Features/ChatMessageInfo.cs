namespace BlackDeck.Features;

public class ChatMessageInfo : BaseChatMessage
{

	[NullableContext(1)]
	public ChatMessageInfo(IApiChannelMessage message, NetworkChatMessage messageInfo) { }

}

