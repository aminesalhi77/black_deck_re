namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardUpgradeConfig", menuName = "ScriptableObject/Configs/CardUpgradeConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class CardUpgradeConfig : BaseConfig, IConfigCardUpgrade, IAutoConfigurable, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ILevelExpList, Int32> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_CardMaxLevel>b__1_0(ILevelExpList x) { }

	}

	private const int brewIndex = 17; //Field offset: 0x0
	[Header("Upgrade Config")]
	[Header("Data")]
	[SerializeField]
	private List<LevelExpList> cardLevelExp; //Field offset: 0x18
	[SerializeField]
	[Space]
	private List<Int32> levelUpSacrificePrices; //Field offset: 0x20
	[SerializeField]
	private List<Int32> levelUpSacrificeExp; //Field offset: 0x28
	[SerializeField]
	private List<Single> levelUpSacrificeExpMultByLevel; //Field offset: 0x30
	[SerializeField]
	[Space]
	private List<Int32> evolveSacrificePrices; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<Int32> abilityUpgradeSacrificePrices; //Field offset: 0x40
	[SerializeField]
	[Space]
	private List<AscensionPrice> ascensionPrices; //Field offset: 0x48
	[SerializeField]
	private List<SoulCraftPrice> soulCraftPrices; //Field offset: 0x50
	[SerializeField]
	private List<EvolveClassPointsBonus> evolveClassPointsBonuses; //Field offset: 0x58
	private List<ObscuredInt> _obscuredLevelUpSacrificePrices; //Field offset: 0x60
	private List<ObscuredInt> _obscuredEvolveSacrificePrices; //Field offset: 0x68
	private List<ObscuredInt> _obscuredAbilityUpgradeSacrificePrices; //Field offset: 0x70
	private Dictionary<RarityType, EvolveClassPointsBonus> _evolveClassPointsBonuses; //Field offset: 0x78
	[Nullable(2)]
	private List<Int32> _cardMaxLevel; //Field offset: 0x80

	public override IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAscensionPrice> AscensionPrices
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ILevelExpList> CardLevelExp
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> CardMaxLevel
	{
		 get { } //Length: 348
	}

	public override IReadOnlyList<ObscuredInt> EvolveSacrificePrices
	{
		 get { } //Length: 8
	}

	public override int GetBrewIndex
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Int32> LevelUpSacrificeExp
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Single> LevelUpSacrificeExpMultByLevel
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ObscuredInt> LevelUpSacrificePrices
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ISoulCraftPrice> SoulCraftPrices
	{
		 get { } //Length: 8
	}

	public CardUpgradeConfig() { }

	public override int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig) { }

	public override IReadOnlyList<ObscuredInt> get_AbilityUpgradeSacrificePrices() { }

	public override IReadOnlyList<IAscensionPrice> get_AscensionPrices() { }

	public override IReadOnlyList<ILevelExpList> get_CardLevelExp() { }

	public override IReadOnlyList<Int32> get_CardMaxLevel() { }

	public override IReadOnlyList<ObscuredInt> get_EvolveSacrificePrices() { }

	public override int get_GetBrewIndex() { }

	public override IReadOnlyList<Int32> get_LevelUpSacrificeExp() { }

	public override IReadOnlyList<Single> get_LevelUpSacrificeExpMultByLevel() { }

	public override IReadOnlyList<ObscuredInt> get_LevelUpSacrificePrices() { }

	public override IReadOnlyList<ISoulCraftPrice> get_SoulCraftPrices() { }

	public override void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp) { }

	public override void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp) { }

	public override int GetCardLevelExp(int level, int rank) { }

	public override int GetCardMaxLevel(int rank, RarityType rarityType, IConfigTownHallCardLevelsCap capConfig) { }

	public override int GetEvolveClassPointsBonus(RarityType rarityType, int rank) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	protected void SetAscensionPricesRawData(List<List`1<Int32>> data) { }

	public override void UpdateConfig(bool strict) { }

}

