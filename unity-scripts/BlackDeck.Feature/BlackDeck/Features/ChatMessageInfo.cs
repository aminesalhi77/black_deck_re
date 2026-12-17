using Nakama;

namespace BlackDeck.Features;

public class ChatMessageInfo : BaseChatMessage
{
	public ChatMessageInfo(IApiChannelMessage message, NetworkChatMessage messageInfo)
		: base(null, null)
	{
	}
}
