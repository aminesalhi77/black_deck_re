namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerLiveOpsEnd : DataHandlerBase<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, IReadOnlyList`1<IDataLootConfig>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IReadOnlyList<IDataLootConfig> <HandleRequest>b__0_0(IDataModelMission m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(0)]
		public IConfigMission missionConfig; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		[NullableContext(0)]
		internal bool <AddMissionsLoot>b__0(DataModelMission m) { }

	}


	public DataHandlerLiveOpsEnd() { }

	private List<DataModelItem> AddMissionsLoot(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataPlayer playerData, IGameRandom random) { }

	private List<DataModelItem> ExchangeExpiredRewards(IDataRequestContext context, IGameTime time, List<DataModelItem> rewards) { }

	private bool ExchangeSoftCurrency(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context, DataRequestLiveOpsEnd request, out List<DataModelItem>& loot) { }

	protected virtual bool HandleRequest(DataRequestLiveOpsEnd request, IDataRequestContext context) { }

}

