using System.Collections.Generic;

namespace BlackDeck.Config;

public class ConfigShopPacks : IConfigShopPacks
{
	private readonly Dictionary<string, IConfigShopPack> _shopPacksMap;

	private readonly Dictionary<string, IConfigShopPack> _shopPacksProductIdMap;

	private readonly Dictionary<string, IConfigShop> _shopConfigMap;

	private readonly Dictionary<string, IConfigShop> _shopByShopPackIdMap;

	public IReadOnlyCollection<IConfigShop> AllShops => null;

	public ConfigShopPacks(IEnumerable<IConfigShop> shopConfigs)
	{
	}

	public IEnumerable<IConfigShopPack> GetPacks(string? shopId)
	{
		return null;
	}

	public IConfigShopPack Get(string id)
	{
		return null;
	}

	public IConfigShop GetShop(string id)
	{
		return null;
	}

	public string GetIdForProductId(string productId)
	{
		return null;
	}

	public IConfigShop GetShopByPackId(string shopPackId)
	{
		return null;
	}
}
