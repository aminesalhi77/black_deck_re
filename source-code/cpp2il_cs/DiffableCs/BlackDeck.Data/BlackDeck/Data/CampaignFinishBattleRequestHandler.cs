namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CampaignFinishBattleRequestHandler : DataHandlerBase<CampaignFinishBattleRequest, CampaignFinishBattleResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelProgressCampaign, Int32> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <TriggerMission>b__3_0(DataModelProgressCampaign level) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public CampaignFinishBattleRequest request; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <WinCampaignBattle>b__0(IConfigTutorialStage t) { }

	}


	public CampaignFinishBattleRequestHandler() { }

	private static Dictionary<String, ICardLevelProgress> AddExpToCardsForBattle(CampaignFinishBattleRequest request, List<IDataEventBase> analytics, IDataRequestContext context, ref bool triggerMission, IGameRandom random, IGameTime time, int countExpBonus = 1) { }

	protected virtual bool HandleRequest(CampaignFinishBattleRequest request, IDataRequestContext context) { }

	private bool TriggerMission(CampaignFinishBattleRequest request, IDataRequestContext context, int oldStars, IGameRandom random, IGameTime time) { }

	private static List<IDataEventBase> WinCampaignBattle(CampaignFinishBattleRequest request, IDataRequestContext context, IReadOnlyList<IDataModelItem> loot, ref bool triggerMission, IGameRandom random, IGameTime time) { }

}

