using Nakama;

namespace BlackDeck.Features;

public class ChatMessage : BaseChatMessage, IChatMessage, IBaseChatMessage
{
	public NetworkUserInfo UserInfo { get; private set; }

	public ChatMessage(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkUserInfo userInfo)
		: base(null, null)
	{
	}

	public void UpdateUserInfo(NetworkUserInfo userInfo)
	{
	}
}
