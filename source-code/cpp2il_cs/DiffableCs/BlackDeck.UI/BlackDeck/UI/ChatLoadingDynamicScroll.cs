namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
[NullableContext(1)]
public class ChatLoadingDynamicScroll : BaseLoadingDynamicScroll<MessageDynamicGrid, MessageElement, MessageDynamic>
{

	public ChatLoadingDynamicScroll() { }

	protected virtual MessageDynamic CreateLoadingElement(bool isNext) { }

}

