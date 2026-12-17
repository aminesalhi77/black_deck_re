namespace BlackDeck;

public sealed class DataEventShopPackPurchase : IDataEventShopPackPurchase, IDataEventBase, IEventBase
{
	public string PackId { get; }

	public bool IsAdReward { get; }

	public DataEventShopPackPurchase(string packId, bool isAdReward)
	{
	}
}
