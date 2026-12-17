namespace BlackDeck.Data;

public class DataEventDeckCardChanged : IDataEventDeckCardChanged, IDataEventBase, IEventBase
{
	public IDataModelCard DeckCard { get; }

	public bool IsUpdateAutoEquipDeck { get; }

	public DataEventDeckCardChanged()
	{
	}

	public DataEventDeckCardChanged(IDataModelCard deckCard)
	{
	}

	public DataEventDeckCardChanged(IDataModelCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}
}
