namespace BlackDeck;

public interface IDataEventDeckCardChanged : IDataEventBase, IEventBase
{
	IDataModelCard DeckCard { get; }

	bool IsUpdateAutoEquipDeck { get; }
}
