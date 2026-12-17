namespace BlackDeck;

public class SubscriptionShopItemConfig : IShopItemConfig
{
	public string Id { get; }

	public string ProductId { get; }

	public SubscriptionShopItemConfig(string id, string productId)
	{
	}
}
