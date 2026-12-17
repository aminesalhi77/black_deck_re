namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ShopPackConfig : IConfigShopPack, IShopItemConfig, ISerializationCallbackReceiver
{
	[FromCsv("%PackID")]
	[SerializeField]
	internal string id; //Field offset: 0x10
	[FromCsv("Tab")]
	[SerializeField]
	internal ShopTabs tab; //Field offset: 0x18
	[FromCsv("Category")]
	[SerializeField]
	internal string category; //Field offset: 0x20
	[FromCsv("MinRank")]
	[SerializeField]
	internal int openRank; //Field offset: 0x28
	[FromCsv("StockLimitType")]
	[SerializeField]
	internal ShopStockLimitType stockLimitType; //Field offset: 0x2C
	[FromCsv("Stock")]
	[SerializeField]
	internal int stock; //Field offset: 0x30
	[FromCsv("Cooldown")]
	[SerializeField]
	internal int cooldown; //Field offset: 0x34
	[FromCsv("ProductId")]
	[SerializeField]
	internal string productId; //Field offset: 0x38
	[FromCsv("ResourceType")]
	[SerializeField]
	internal ResourceType resourceType; //Field offset: 0x40
	[FromCsv("SoftCurrency")]
	[SerializeField]
	internal string softCurrency; //Field offset: 0x48
	[FromCsv("Price")]
	[SerializeField]
	internal int price; //Field offset: 0x50
	[FromCsv("Tag")]
	[SerializeField]
	internal string tag; //Field offset: 0x58
	[FromCsv("Profit")]
	[SerializeField]
	internal int profit; //Field offset: 0x60
	[FromCsv("LootPackage")]
	[SerializeField]
	internal string lootPackageId; //Field offset: 0x68
	[SerializeField]
	internal ConfigStatisticCondition[] conditions; //Field offset: 0x70
	[SerializeField]
	private string conditionsRaw; //Field offset: 0x78
	[SerializeField]
	internal int discount; //Field offset: 0x80
	[SerializeField]
	internal string tagSprite; //Field offset: 0x88
	[HideInInspector]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	internal String[] itemGroupRaw; //Field offset: 0x90
	[SerializeField]
	private GameItemGroup gameItemGroup; //Field offset: 0x98
	private ObscuredInt _obscuredStockLimitType; //Field offset: 0xA0
	private ObscuredInt _obscuredStock; //Field offset: 0xB4
	private ObscuredInt _obscuredCooldown; //Field offset: 0xC8
	private ObscuredInt _obscuredPrice; //Field offset: 0xDC
	private ObscuredInt _obscuredResourceType; //Field offset: 0xF0
	[CompilerGenerated]
	private ShopPriceType <PriceType>k__BackingField; //Field offset: 0x104

	private override string BlackDeck.IConfigShopPack.Category
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigShopPack.CoolDown
	{
		private get { } //Length: 48
	}

	private override IGameItemGroup BlackDeck.IConfigShopPack.GameItemGroup
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigShopPack.LootPackageId
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigShopPack.OpenRank
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigShopPack.Price
	{
		private get { } //Length: 48
	}

	private override ResourceType BlackDeck.IConfigShopPack.ResourceType
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigShopPack.SoftCurrency
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigShopPack.Stock
	{
		private get { } //Length: 48
	}

	private override ShopStockLimitType BlackDeck.IConfigShopPack.StockLimitType
	{
		private get { } //Length: 48
	}

	private override ShopTabs BlackDeck.IConfigShopPack.Tab
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigShopPack.TagSprite
	{
		private get { } //Length: 8
	}

	public override IEnumerable<IConfigStatisticCondition> Conditions
	{
		 get { } //Length: 8
	}

	public override int Discount
	{
		 get { } //Length: 8
	}

	public override string Id
	{
		 get { } //Length: 8
	}

	public private override ShopPriceType PriceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string ProductId
	{
		 get { } //Length: 8
	}

	public override int Profit
	{
		 get { } //Length: 8
	}

	public ShopPackConfig() { }

	private override string BlackDeck.IConfigShopPack.get_Category() { }

	private override int BlackDeck.IConfigShopPack.get_CoolDown() { }

	private override IGameItemGroup BlackDeck.IConfigShopPack.get_GameItemGroup() { }

	private override string BlackDeck.IConfigShopPack.get_LootPackageId() { }

	private override int BlackDeck.IConfigShopPack.get_OpenRank() { }

	private override int BlackDeck.IConfigShopPack.get_Price() { }

	private override ResourceType BlackDeck.IConfigShopPack.get_ResourceType() { }

	private override string BlackDeck.IConfigShopPack.get_SoftCurrency() { }

	private override int BlackDeck.IConfigShopPack.get_Stock() { }

	private override ShopStockLimitType BlackDeck.IConfigShopPack.get_StockLimitType() { }

	private override ShopTabs BlackDeck.IConfigShopPack.get_Tab() { }

	private override string BlackDeck.IConfigShopPack.get_TagSprite() { }

	public override IEnumerable<IConfigStatisticCondition> get_Conditions() { }

	public override int get_Discount() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public override ShopPriceType get_PriceType() { }

	public override string get_ProductId() { }

	public override int get_Profit() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_PriceType(ShopPriceType value) { }

	private void SetTag(string tag) { }

}

