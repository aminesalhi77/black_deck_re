namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DataConfig", menuName = "ScriptableObject/Configs/DataConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class DataConfig : BaseConfig, IConfigData, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		[Nullable(0)]
		public string productId; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		[NullableContext(0)]
		internal bool <IsExternalShopAvailable>b__0(ExternalPurchaseBonus x) { }

	}

	[Header("In-app purchases")]
	[SerializeField]
	private List<InAppPrices> inAppPricesList; //Field offset: 0x18
	[SerializeField]
	private List<String> inSubscribePricesList; //Field offset: 0x20
	[SerializeField]
	private ExternalPurchaseBonus[] externalPurchaseBonusData; //Field offset: 0x28
	[Header("Player ranks")]
	[SerializeField]
	private List<DataPlayerRank> ranksData; //Field offset: 0x30
	[Header("Default Data")]
	[SerializeField]
	private List<String> defaultCardIds; //Field offset: 0x38
	[SerializeField]
	private List<DataDeckDefault> defaultDeck; //Field offset: 0x40
	[SerializeField]
	private int defaultLevelOpen; //Field offset: 0x48
	[SerializeField]
	private List<DataResource> defaultResources; //Field offset: 0x50
	private IReadOnlyList<IDataResource> _defaultResources; //Field offset: 0x58
	private IReadOnlyList<IDataDeckDefault> _defaultDeck; //Field offset: 0x60

	public override IReadOnlyList<String> DefaultCardIds
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataDeckDefault> DefaultDeck
	{
		 get { } //Length: 140
	}

	public override int DefaultLevelOpen
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataPlayerRank> RanksData
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IDataResource> ResourceData
	{
		 get { } //Length: 140
	}

	public DataConfig() { }

	public override int ClampExpToRank(int exp, out int reachedRank) { }

	public override IInAppProductsConfig CreateInAppProductsConfig() { }

	public override IReadOnlyList<String> get_DefaultCardIds() { }

	public override IReadOnlyList<IDataDeckDefault> get_DefaultDeck() { }

	public override int get_DefaultLevelOpen() { }

	public override IReadOnlyList<IDataPlayerRank> get_RanksData() { }

	public override IReadOnlyList<IDataResource> get_ResourceData() { }

	public override int GetExpSumToRank(int rank) { }

	public override int GetExpToRank(int rank) { }

	public override int GetRank(int rank, int exp) { }

	public override int GetResourceStartValue(ResourceType type) { }

	public override bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus) { }

	public override void UpdateConfig(bool strict) { }

}

