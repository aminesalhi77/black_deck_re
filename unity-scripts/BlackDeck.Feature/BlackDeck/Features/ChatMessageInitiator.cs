using Nakama;

namespace BlackDeck.Features;

public class ChatMessageInitiator : BaseChatMessage, IChatMessageInitiator, IBaseChatMessage
{
	public NetworkChatMessageContentInitiator ContentInitiator { get; }

	public ChatMessageInitiator(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentInitiator contentInitiator)
		: base(null, null)
	{
	}
}
