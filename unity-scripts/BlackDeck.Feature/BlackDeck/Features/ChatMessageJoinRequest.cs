using Nakama;

namespace BlackDeck.Features;

public class ChatMessageJoinRequest : ChatMessage, IChatMessageJoinRequest, IChatMessage, IBaseChatMessage
{
	public NetworkChatMessageContentJoinRequest ContentJoinRequest { get; }

	public ChatMessageJoinRequest(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo, NetworkChatMessageContentJoinRequest contentJoinRequest)
		: base(null, null, null)
	{
	}
}
