namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelMarketLootItem
{

	public string Id
	{
		 get { } //Length: 0
	}

	public bool IsPurchase
	{
		 get { } //Length: 0
	}

	public IDataModelItem Item
	{
		 get { } //Length: 0
	}

	public int Price
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public bool get_IsPurchase() { }

	public IDataModelItem get_Item() { }

	public int get_Price() { }

}

