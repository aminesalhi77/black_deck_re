using Nakama;

namespace BlackDeck.Features;

public class ChatMessageAnnouncement : BaseChatMessage, IChatMessageAnnouncement, IBaseChatMessage
{
	public NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement { get; }

	public ChatMessageAnnouncement(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContentGuildAnnouncement contentGuildAnnouncement)
		: base(null, null)
	{
	}
}
