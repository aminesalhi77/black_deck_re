using Nakama;

namespace BlackDeck.Features;

public class ChatMessageGuildEdit : BaseChatMessage, IChatMessageGuildEdit, IBaseChatMessage
{
	public NetworkChatMessageContentGuildEdit ContentGuildEdit { get; }

	public ChatMessageGuildEdit(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildEdit contentGuildEdit)
		: base(null, null)
	{
	}
}
