namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelMarketSlot
{

	public bool IsLock
	{
		 get { } //Length: 0
	}

	public IDataModelMarketLootItem Item
	{
		 get { } //Length: 0
	}

	public bool get_IsLock() { }

	public IDataModelMarketLootItem get_Item() { }

}

