namespace BlackDeck;

public interface IDataEventCardCollectionLimitReached : IDataEventBase, IEventBase
{
	bool IsUnitCardsLimitReached { get; }

	bool IsHeroCardsLimitReached { get; }
}
