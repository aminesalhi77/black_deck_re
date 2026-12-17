using Nakama;

namespace BlackDeck.Features;

public class ChatMessageTransfer : BaseChatMessage, IChatMessageTransfer, IBaseChatMessage
{
	public NetworkChatMessageContentTransfer ContentTransfer { get; }

	public ChatMessageTransfer(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentTransfer contentTransfer)
		: base(null, null)
	{
	}
}
