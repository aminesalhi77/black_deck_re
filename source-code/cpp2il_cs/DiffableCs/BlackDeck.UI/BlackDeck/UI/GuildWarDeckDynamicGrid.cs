namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GuildWarDeckDynamicGrid : DynamicGrid<DeckPanel, DeckDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GuildWarDeckDynamicGrid() { }

	protected virtual DynamicElement<DeckPanel, DeckDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

