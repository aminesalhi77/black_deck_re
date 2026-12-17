namespace BlackDeck;

public interface IDataEventMarketLootRefresh : IDataEventBase, IEventBase
{

	public bool IsBuy
	{
		 get { } //Length: 0
	}

	public int TimeToFree
	{
		 get { } //Length: 0
	}

	public bool get_IsBuy() { }

	public int get_TimeToFree() { }

}

