namespace BlackDeck;

public interface IDataEventCardFoilReset : IDataEventBase, IEventBase
{
	int ResetLevelsCount { get; }

	int ReturnEssenceAmount { get; }

	int LeftFoilCardsCount { get; }

	string CardId { get; }

	SourceData Source { get; }
}
