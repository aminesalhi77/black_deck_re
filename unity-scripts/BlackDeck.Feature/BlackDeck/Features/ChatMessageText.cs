using Nakama;

namespace BlackDeck.Features;

public class ChatMessageText : ChatMessage, IChatMessageText, IChatMessage, IBaseChatMessage
{
	public string MessageText { get; private set; }

	public ChatMessageText(IApiChannelMessage message, NetworkChatMessage messageInfo, NetworkChatMessageContent contentMessage)
		: base(null, null, null)
	{
	}

	public override void UpdateMessage(IApiChannelMessage newMessage)
	{
	}
}
