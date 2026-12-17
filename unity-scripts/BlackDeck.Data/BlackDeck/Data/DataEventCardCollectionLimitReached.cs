namespace BlackDeck.Data;

public sealed class DataEventCardCollectionLimitReached : IDataEventCardCollectionLimitReached, IDataEventBase, IEventBase
{
	public bool IsUnitCardsLimitReached { get; set; }

	public bool IsHeroCardsLimitReached { get; set; }
}
