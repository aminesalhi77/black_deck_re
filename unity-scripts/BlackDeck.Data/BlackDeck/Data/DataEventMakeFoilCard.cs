namespace BlackDeck.Data;

public class DataEventMakeFoilCard : IDataEventMakeFoilCard, IDataEventBase, IEventBase
{
	public IDataModelCard CardModel { get; }

	public bool IsMigration { get; }

	public string Source { get; }

	public int FoilCardsCount { get; }

	public DataEventMakeFoilCard(IDataModelCard cardModel, string source, int foilCardsCount)
	{
	}

	public DataEventMakeFoilCard(IDataModelCard cardModel, bool isMigration, int foilCardsCount)
	{
	}
}
