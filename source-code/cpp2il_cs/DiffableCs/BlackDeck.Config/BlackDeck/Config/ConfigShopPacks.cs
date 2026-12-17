namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigShopPacks : IConfigShopPacks
{
	private readonly Dictionary<String, IConfigShopPack> _shopPacksMap; //Field offset: 0x10
	private readonly Dictionary<String, IConfigShopPack> _shopPacksProductIdMap; //Field offset: 0x18
	private readonly Dictionary<String, IConfigShop> _shopConfigMap; //Field offset: 0x20
	private readonly Dictionary<String, IConfigShop> _shopByShopPackIdMap; //Field offset: 0x28

	public override IReadOnlyCollection<IConfigShop> AllShops
	{
		 get { } //Length: 80
	}

	public ConfigShopPacks(IEnumerable<IConfigShop> shopConfigs) { }

	public override IConfigShopPack Get(string id) { }

	public override IReadOnlyCollection<IConfigShop> get_AllShops() { }

	public override string GetIdForProductId(string productId) { }

	public override IEnumerable<IConfigShopPack> GetPacks(string shopId) { }

	public override IConfigShop GetShop(string id) { }

	public override IConfigShop GetShopByPackId(string shopPackId) { }

}

