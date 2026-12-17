using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigShopPack : IShopItemConfig
{
	ConfigEnums.ShopTabs Tab { get; }

	string Category { get; }

	int OpenRank { get; }

	ConfigEnums.ShopStockLimitType StockLimitType { get; }

	int Stock { get; }

	int CoolDown { get; }

	int Price { get; }

	string TagSprite { get; }

	string LootPackageId { get; }

	IGameItemGroup GameItemGroup { get; }

	int Profit { get; }

	ConfigEnums.ResourceType ResourceType { get; }

	string SoftCurrency { get; }

	int Discount { get; }

	ConfigEnums.ShopPriceType PriceType { get; }

	IEnumerable<IConfigStatisticCondition> Conditions { get; }
}
