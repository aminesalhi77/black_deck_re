namespace BlackDeck.Features;

public class ChatNewMessagesLabel : BaseChatMessage, IChatNewMessagesLabel, IBaseChatMessage
{
	public ChatNewMessagesLabel()
		: base(null, null)
	{
	}
}
