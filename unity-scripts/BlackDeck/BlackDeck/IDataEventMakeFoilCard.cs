namespace BlackDeck;

public interface IDataEventMakeFoilCard : IDataEventBase, IEventBase
{
	IDataModelCard CardModel { get; }

	bool IsMigration { get; }

	string Source { get; }

	int FoilCardsCount { get; }
}
