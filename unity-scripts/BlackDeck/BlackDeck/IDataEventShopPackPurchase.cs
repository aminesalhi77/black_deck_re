namespace BlackDeck;

public interface IDataEventShopPackPurchase : IDataEventBase, IEventBase
{
	string PackId { get; }

	bool IsAdReward { get; }
}
