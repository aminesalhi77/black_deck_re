namespace BlackDeck.UI;

public class ChatLoadingDynamicScroll : BaseLoadingDynamicScroll<MessageDynamicGrid, MessageElement, MessageDynamic>
{
	protected override MessageDynamic CreateLoadingElement(bool isNext)
	{
		return null;
	}
}
