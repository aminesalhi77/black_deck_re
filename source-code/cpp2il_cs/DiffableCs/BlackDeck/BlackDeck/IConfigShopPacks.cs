namespace BlackDeck;

[NullableContext(1)]
public interface IConfigShopPacks
{

	public IReadOnlyCollection<IConfigShop> AllShops
	{
		 get { } //Length: 0
	}

	public IConfigShopPack Get(string id) { }

	public IReadOnlyCollection<IConfigShop> get_AllShops() { }

	public string GetIdForProductId(string productId) { }

	public IEnumerable<IConfigShopPack> GetPacks(string shopId = null) { }

	public IConfigShop GetShop(string id) { }

	public IConfigShop GetShopByPackId(string shopPackId) { }

}

