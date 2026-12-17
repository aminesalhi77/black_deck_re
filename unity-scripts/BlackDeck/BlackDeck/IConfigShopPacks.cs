using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigShopPacks
{
	IReadOnlyCollection<IConfigShop> AllShops { get; }

	IEnumerable<IConfigShopPack> GetPacks(string? shopId = null);

	IConfigShopPack Get(string id);

	IConfigShop GetShop(string id);

	string GetIdForProductId(string productId);

	IConfigShop GetShopByPackId(string shopPackId);
}
