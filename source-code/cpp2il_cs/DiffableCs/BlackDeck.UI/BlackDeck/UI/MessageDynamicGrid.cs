namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class MessageDynamicGrid : DynamicGrid<MessageElement, MessageDynamic>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public MessageDynamicGrid() { }

	protected virtual DynamicElement<MessageElement, MessageDynamic> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

