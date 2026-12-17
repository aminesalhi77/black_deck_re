namespace BlackDeck.UI;

public sealed class GuildShopItemWindowData : WindowData
{
	public IConfigGuildShopSlot ConfigGuildShopSlot { get; }

	public IDataModelItem LootItem { get; }

	public bool IsLevelLocked { get; }

	public bool IsLimitLocked { get; }

	public GuildShopItemWindowData(IConfigGuildShopSlot configGuildShopSlot, IDataModelItem lootItem, bool isLevelLocked, bool isLimitLocked)
	{
	}
}
