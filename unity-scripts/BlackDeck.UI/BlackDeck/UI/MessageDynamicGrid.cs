namespace BlackDeck.UI;

public class MessageDynamicGrid : DynamicGrid<MessageElement, MessageDynamic>
{
	protected override string ElementPoolTag => null;

	protected override DynamicElement<MessageElement, MessageDynamic> CreateDynamicElement()
	{
		return null;
	}
}
