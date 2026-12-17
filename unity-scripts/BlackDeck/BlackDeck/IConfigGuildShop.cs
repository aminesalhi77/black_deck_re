using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildShop
{
	IReadOnlyList<IConfigGuildShopSlot> ShopSlots { get; }

	int GetShopSlotsCountByLevel(int guildLevel);
}
