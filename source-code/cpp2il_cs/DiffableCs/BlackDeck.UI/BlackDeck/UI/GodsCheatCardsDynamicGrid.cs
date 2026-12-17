namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsCheatCardsDynamicGrid : CardsDynamicGrid
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public GodsCheatCardsDynamicGrid() { }

	protected virtual DynamicElement<CardUI, ICardBase> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

