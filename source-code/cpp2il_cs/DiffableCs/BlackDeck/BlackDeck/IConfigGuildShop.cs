namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildShop
{

	public IReadOnlyList<IConfigGuildShopSlot> ShopSlots
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildShopSlot> get_ShopSlots() { }

	public int GetShopSlotsCountByLevel(int guildLevel) { }

}

