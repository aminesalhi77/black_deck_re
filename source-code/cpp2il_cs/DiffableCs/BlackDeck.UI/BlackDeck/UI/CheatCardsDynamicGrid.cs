namespace BlackDeck.UI;

public class CheatCardsDynamicGrid : CardsDynamicGrid
{

	public CheatCardsDynamicGrid() { }

	[NullableContext(1)]
	protected virtual DynamicElement<CardUI, ICardBase> CreateDynamicElement() { }

}

