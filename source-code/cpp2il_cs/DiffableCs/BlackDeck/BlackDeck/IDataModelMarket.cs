namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelMarket
{

	public IReadOnlyDictionary<String, Int32> GetBuyCap
	{
		 get { } //Length: 0
	}

	public DateTime GetRefreshTime
	{
		 get { } //Length: 0
	}

	public bool Refreshed
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelMarketSlot> Slots
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> get_GetBuyCap() { }

	public DateTime get_GetRefreshTime() { }

	public bool get_Refreshed() { }

	public IReadOnlyList<IDataModelMarketSlot> get_Slots() { }

}

