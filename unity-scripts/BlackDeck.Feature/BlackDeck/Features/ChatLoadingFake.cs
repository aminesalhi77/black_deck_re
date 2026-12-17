namespace BlackDeck.Features;

public class ChatLoadingFake : BaseChatMessage, IChatLoadingFake, IBaseChatMessage
{
	public ChatLoadingFake()
		: base(null, null)
	{
	}
}
