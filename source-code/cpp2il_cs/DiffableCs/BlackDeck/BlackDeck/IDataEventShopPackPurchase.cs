namespace BlackDeck;

public interface IDataEventShopPackPurchase : IDataEventBase, IEventBase
{

	public bool IsAdReward
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string PackId
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public bool get_IsAdReward() { }

	[NullableContext(1)]
	public string get_PackId() { }

}

