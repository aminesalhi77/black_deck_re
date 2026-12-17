namespace BlackDeck;

public interface IDataEventCardFoilLevelPurchased : IDataEventBase, IEventBase
{
	string CardId { get; }

	string Source { get; }

	int LevelsCount { get; }

	int TotalPrice { get; }

	bool IsMaxUpgrade { get; }
}
