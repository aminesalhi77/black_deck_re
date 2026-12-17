namespace BlackDeck;

public interface IDataEventCardCollectionLimitReached : IDataEventBase, IEventBase
{

	public bool IsHeroCardsLimitReached
	{
		 get { } //Length: 0
	}

	public bool IsUnitCardsLimitReached
	{
		 get { } //Length: 0
	}

	public bool get_IsHeroCardsLimitReached() { }

	public bool get_IsUnitCardsLimitReached() { }

}

