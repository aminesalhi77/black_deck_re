namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class SummonConfigRaw : SummonConfig, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<DataSummonItem> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CreteSummonPanels>b__15_0(DataSummonItem x, DataSummonItem y) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public SummonProbabilityRaw probability; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <CreteSummonPanels>b__1(SummonCardsRaw x) { }

	}

	private const string HERO = "Hero"; //Field offset: 0x0
	private const string REGULAR = "Regular"; //Field offset: 0x0
	private const string ELITE = "Elite"; //Field offset: 0x0
	private const string PREMIUM = "Premium"; //Field offset: 0x0
	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityRegular; //Field offset: 0x38
	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityElite; //Field offset: 0x40
	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityHero; //Field offset: 0x48
	[SerializeField]
	private SummonProbabilityRaw[] summonProbabilityPremium; //Field offset: 0x50
	[SerializeField]
	private SummonCardsRaw[] summonCardsRegular; //Field offset: 0x58
	[SerializeField]
	private SummonCardsRaw[] summonCardsElite; //Field offset: 0x60
	[SerializeField]
	private SummonCardsRaw[] summonCardsHero; //Field offset: 0x68
	[SerializeField]
	private SummonCardsRaw[] summonCardsPremium; //Field offset: 0x70
	[SerializeField]
	private SummonPriceRaw summonPrice; //Field offset: 0x78

	public SummonConfigRaw() { }

	private DataSummonItem CreteSummonPanel(SummonProbabilityRaw probability, SummonCardsRaw card, SummonRarityType summonRarityType) { }

	private DataSummonPanelConfig CreteSummonPanels(string name, SummonProbabilityRaw[] probabilitys, SummonCardsRaw[] cards, string price) { }

	private SummonRarityType GetSummonRarityType(string name, RarityType rarityType) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

