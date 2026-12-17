namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerGodsSummon : DataHandlerBase<DataRequestGodsSummon, DataResultGodsSummon>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public DateTime currentTime; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <SetupTutorial>b__0(IConfigCard c) { }

		[NullableContext(0)]
		internal bool <SetupTutorial>b__1(IConfigCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public IConfigGodsSummonItem summonItem; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <GetNextSummonShards>b__0(DataModelCard card) { }

		[NullableContext(0)]
		internal bool <GetNextSummonShards>b__1(IConfigGodsSummonItem i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public IConfigCard configCard; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <GenerateGodShardItem>b__0(DataModelCard c) { }

		[NullableContext(0)]
		internal bool <GenerateGodShardItem>b__1(ISummonItem item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public IConfigGodsSummonItem randomItem; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <GetRandomAmountFromItem>b__0(DataModelCard card) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string cardName; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetUnlockPrice>b__0(IFragmentSummonCardConfig f) { }

	}


	public DataHandlerGodsSummon() { }

	private void AddItemTutorial(List<IConfigCard> cards, int count, List<DataModelItem> rewards, List<ISummonItem> summonItems, IDataRequestContext context, IGameRandom random) { }

	private SummonGodShardItem GenerateGodShardItem(IDataRequestContext context, IConfigCard configCard, int receivedAmount, IReadOnlyList<ISummonItem> previousItems) { }

	private int GetAllUpgradePrice(IDataRequestContext context, CardTypes cardType, int rank) { }

	private ISummonItem GetNextSummonShards(IDataRequestContext context, IReadOnlyList<String> topPowerIds, IReadOnlyList<ISummonItem> previousItems, IGameRandom random, IGameTime time) { }

	private int GetRandomAmountFromItem(IDataRequestContext context, IConfigGodsSummonItem randomItem, int allShardAmount, IGameRandom random) { }

	private int GetShardAmount(IDataRequestContext context, string itemId, IReadOnlyList<ISummonItem> items) { }

	public int GetUnlockPrice(IConfig config, string cardName) { }

	private int GetUpgradePrice(IConfig config, CardTypes cardType, int rank) { }

	protected virtual bool HandleRequest(DataRequestGodsSummon request, IDataRequestContext context) { }

	private bool IsMaxPromote(IDataRequestContext context, DataModelCard card, IReadOnlyList<ISummonItem> items) { }

	private void SetupTutorial(DataRequestGodsSummon request, IDataRequestContext context, List<DataModelItem> rewards, List<ISummonItem> summonItems, IGameRandom random, IGameTime time) { }

}

