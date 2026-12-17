namespace BlackDeck.UI;

public sealed class GuildShopDynamicController
{
	public IConfigGuildShopSlot ConfigGuildShopSlot { get; private set; }

	public bool IsSlotOpen { get; private set; }

	public int PurchaseCount { get; private set; }

	public GuildShopDynamicController(IConfigGuildShopSlot configGuildShopSlot, bool isSlotOpen, int purchaseCount)
	{
	}

	public void UpdatePurchaseCount(int purchaseCount)
	{
	}
}
