namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureSummon : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public string summonType; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		[NullableContext(0)]
		internal bool <GetSummonPanel>b__0(IDataSummonPanel item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public SummonRarityType rarity; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetSummonItem>b__0(IDataSummonItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public string summonType; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <GetSummonPanelConfig>b__0(IDataSummonPanelConfig p) { }

	}

	private DataFeatureLiveOps _featureLiveOps; //Field offset: 0x20

	public DataFeatureSummon() { }

	public int GetChipPrice(string summonType) { }

	public RarityType GetRarityType(SummonRarityType summonRarityType) { }

	public string GetSummonChipCurrency(string summonType) { }

	public IDataSummonItem GetSummonItem(string summonType, SummonRarityType rarity) { }

	public IDataSummonPanel GetSummonPanel(string summonType) { }

	public IDataSummonPanelConfig GetSummonPanelConfig(string summonType) { }

	public int GetSummonPrice(string summonType) { }

	public int GetSummonPrice10(string summonType) { }

	public int GetSummonPriceCustom(string summonType, int summonCount) { }

	internal virtual void OnInitialize(IDataContext context) { }

}

