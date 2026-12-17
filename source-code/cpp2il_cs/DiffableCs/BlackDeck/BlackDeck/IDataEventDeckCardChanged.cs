namespace BlackDeck;

public interface IDataEventDeckCardChanged : IDataEventBase, IEventBase
{

	[Nullable(1)]
	public IDataModelCard DeckCard
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public bool IsUpdateAutoEquipDeck
	{
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public IDataModelCard get_DeckCard() { }

	public bool get_IsUpdateAutoEquipDeck() { }

}

