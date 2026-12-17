namespace BlackDeck.UI;

public class NewMessagesLabelPanel : BaseMessagePanel
{

	public NewMessagesLabelPanel() { }

	[NullableContext(1)]
	public virtual float GetHeight(IBaseChatMessage chatMessage) { }

}

