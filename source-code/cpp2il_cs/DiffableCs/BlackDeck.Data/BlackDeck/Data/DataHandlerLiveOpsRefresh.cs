namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerLiveOpsRefresh : DataHandlerBase<DataRequestLiveOpsRefresh, DataResultLiveOpsRefresh>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, Boolean> <>9__1_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IConfigLiveOpsEvent, IConfigLiveOpsEvent> <>9__1_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <AllRelatedEventsEnded>b__1_1(IConfigLiveOpsEvent liveOps) { }

		[NullableContext(0)]
		internal IConfigLiveOpsEvent <AllRelatedEventsEnded>b__1_2(IConfigLiveOpsEvent liveOps) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass0_0
	{
		public DateTime time; //Field offset: 0x0
		public bool isRefresh; //Field offset: 0x8
		[Nullable(0)]
		public DataHandlerLiveOpsRefresh <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public DataPlayer playerData; //Field offset: 0x18
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x20
		[Nullable(0)]
		public DataRequestLiveOpsRefresh request; //Field offset: 0x28

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass0_1
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<String, DataModelLiveOps> liveOpsPair; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass0_2
	{
		[Nullable(0)]
		public IConfigLiveOpsEvent liveOpsConfig; //Field offset: 0x0
		public bool isChangedState; //Field offset: 0x8

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass0_3
	{
		public DateTime announcementTime; //Field offset: 0x0
		public DateTime startTime; //Field offset: 0x8
		public LiveOpsStatus status; //Field offset: 0x10
		public bool isActiveStatus; //Field offset: 0x14
		public DateTime calculatingResultsTime; //Field offset: 0x18
		public DateTime endTime; //Field offset: 0x20
		public DateTime postLeaderboardTime; //Field offset: 0x28

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal IConfigLiveOpsEvent <AllRelatedEventsEnded>b__0(string id) { }

		internal bool <AllRelatedEventsEnded>g__IsLiveOpsInProgress|3(IConfigLiveOpsEvent configLiveOpsEvent) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public DataModelShopPack shopPack; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <UpdateShopPacks>b__0(IConfigShopPack x) { }

	}


	public DataHandlerLiveOpsRefresh() { }

	[CompilerGenerated]
	private void <HandleRequest>g__UpdateLiveOps|0_0(ref <>c__DisplayClass0_0 unnamed_param_0, ref <>c__DisplayClass0_1 unnamed_param_1, ref <>c__DisplayClass0_2 unnamed_param_2, ref <>c__DisplayClass0_3 unnamed_param_3) { }

	[CompilerGenerated]
	private void <HandleRequest>g__UpdateNewbieLiveOps|0_1(ref <>c__DisplayClass0_0 unnamed_param_0, ref <>c__DisplayClass0_1 unnamed_param_1, ref <>c__DisplayClass0_2 unnamed_param_2, ref <>c__DisplayClass0_3 unnamed_param_3) { }

	private static bool AllRelatedEventsEnded(IConfigLiveOpsEvent liveOpsConfig, IDataRequestContext context) { }

	protected virtual bool HandleRequest(DataRequestLiveOpsRefresh request, IDataRequestContext context) { }

	private bool ResetEventMissions(DataPlayer playerData, IConfigLiveOpsEvent liveOpsConfig) { }

	public static void SetStatus(DataModelLiveOps liveOps, LiveOpsStatus newStatus, ref bool isChanged) { }

	private bool StartEvent(IConfig config, IConfigLiveOpsEvent liveOpsConfig, DataModelLiveOps liveOps) { }

	private bool TryTriggerNewbieEvent(IDataContext context, IConfigLiveOpsEvent config, DataModelLiveOps model, Dictionary<String, DataModelLiveOps> liveops) { }

	private void UpdateShopPacks(IDataRequestContext context, IConfigShop configShop) { }

}

