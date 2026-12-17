using Nakama;

namespace BlackDeck.Features;

public class ChatMessageGuildCreate : BaseChatMessage
{
	public ChatMessageGuildCreate(IApiChannelMessage message, NetworkChatMessage messageInfo)
		: base(null, null)
	{
	}
}
