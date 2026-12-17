namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EquipmentTableConfig", menuName = "ScriptableObject/Equipment/EquipmentTableConfig", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class EquipmentTableConfig : BaseConfig, IConfigEquipmentTable, IAutoConfigurable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <GetEquipmentMultiplier>b__0(RarityMultiplierConfig r) { }

		[NullableContext(0)]
		internal bool <GetEquipmentMultiplier>b__1(SetMultiplierConfig s) { }

		[NullableContext(0)]
		internal bool <GetEquipmentMultiplier>b__2(RankMultiplierConfig r) { }

		[NullableContext(0)]
		internal bool <GetEquipmentMultiplier>b__3(SlotMultiplierConfig s) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <GetPriceLevelUp>b__0(UpgradePriceByRankAndLevelConfig p) { }

		internal bool <GetPriceLevelUp>b__1(UpgradePriceByLevelConfig p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public IDataModelEquipment equipment; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <GetExtraSellPrice>b__0(ExtraSellPriceByRankAndLevelConfig c) { }

		internal bool <GetExtraSellPrice>b__1(ExtraSellPriceByLevelConfig p) { }

	}

	[SerializeField]
	private List<UpgradePriceByRankAndLevelConfig> upgradePriceByRankAndLevels; //Field offset: 0x18
	[SerializeField]
	private List<RarityMultiplierConfig> rarityMultipliers; //Field offset: 0x20
	[SerializeField]
	private List<SetMultiplierConfig> setMultipliers; //Field offset: 0x28
	[SerializeField]
	private List<RankMultiplierConfig> rankMultipliers; //Field offset: 0x30
	[SerializeField]
	private List<SlotMultiplierConfig> slotMultipliers; //Field offset: 0x38
	[SerializeField]
	private BasePriceConfig basePrices; //Field offset: 0x40
	[SerializeField]
	private List<CounterWeightsConfig> counterWeights; //Field offset: 0x48
	[SerializeField]
	private List<ExtraSellPriceByRankAndLevelConfig> extraSellPriceByRankAndLevels; //Field offset: 0x50
	private Dictionary<EquipmentRarity, Int32[]> _attributeLevelBuyRarity; //Field offset: 0x58

	public EquipmentTableConfig() { }

	public override int GetAttributeLevelByRarity(EquipmentRarity rarity, int number) { }

	public override int GetBuyPrice(IDataModelEquipment equipment) { }

	[NullableContext(0)]
	private ValueTuple<Single, Single, Single, Single> GetEquipmentMultiplier(IDataModelEquipment equipment) { }

	private int GetExtraSellPrice(IDataModelEquipment equipment) { }

	public override int GetPriceLevelUp(IDataModelEquipment equipment) { }

	private int GetRandomValue(List<Int32> weights, IGameRandom random) { }

	public override int GetRandomWeightsValue(int level, IGameRandom random) { }

	public override int GetSellPrice(IDataModelEquipment equipment) { }

	public override void UpdateConfig(bool strict) { }

}

