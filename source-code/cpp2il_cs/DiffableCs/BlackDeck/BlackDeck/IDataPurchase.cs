namespace BlackDeck;

[NullableContext(2)]
public interface IDataPurchase : IShopItemConfig
{

	public bool IsConsumed
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Loot
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public string OfferId
	{
		 get { } //Length: 0
	}

	public string PlacementId
	{
		 get { } //Length: 0
	}

	public long Time
	{
		 get { } //Length: 0
	}

	public bool get_IsConsumed() { }

	[NullableContext(1)]
	public IReadOnlyList<IDataModelItem> get_Loot() { }

	public string get_OfferId() { }

	public string get_PlacementId() { }

	public long get_Time() { }

}

