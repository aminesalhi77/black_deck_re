namespace BlackDeck;

[NullableContext(1)]
public interface IConfigShopPack : IShopItemConfig
{

	public string Category
	{
		 get { } //Length: 0
	}

	public IEnumerable<IConfigStatisticCondition> Conditions
	{
		 get { } //Length: 0
	}

	public int CoolDown
	{
		 get { } //Length: 0
	}

	public int Discount
	{
		 get { } //Length: 0
	}

	public IGameItemGroup GameItemGroup
	{
		 get { } //Length: 0
	}

	public string LootPackageId
	{
		 get { } //Length: 0
	}

	public int OpenRank
	{
		 get { } //Length: 0
	}

	public int Price
	{
		 get { } //Length: 0
	}

	public ShopPriceType PriceType
	{
		 get { } //Length: 0
	}

	public int Profit
	{
		 get { } //Length: 0
	}

	public ResourceType ResourceType
	{
		 get { } //Length: 0
	}

	public string SoftCurrency
	{
		 get { } //Length: 0
	}

	public int Stock
	{
		 get { } //Length: 0
	}

	public ShopStockLimitType StockLimitType
	{
		 get { } //Length: 0
	}

	public ShopTabs Tab
	{
		 get { } //Length: 0
	}

	public string TagSprite
	{
		 get { } //Length: 0
	}

	public string get_Category() { }

	public IEnumerable<IConfigStatisticCondition> get_Conditions() { }

	public int get_CoolDown() { }

	public int get_Discount() { }

	public IGameItemGroup get_GameItemGroup() { }

	public string get_LootPackageId() { }

	public int get_OpenRank() { }

	public int get_Price() { }

	public ShopPriceType get_PriceType() { }

	public int get_Profit() { }

	public ResourceType get_ResourceType() { }

	public string get_SoftCurrency() { }

	public int get_Stock() { }

	public ShopStockLimitType get_StockLimitType() { }

	public ShopTabs get_Tab() { }

	public string get_TagSprite() { }

}

