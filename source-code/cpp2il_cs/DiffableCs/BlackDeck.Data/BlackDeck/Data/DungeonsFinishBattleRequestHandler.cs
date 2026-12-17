namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DungeonsFinishBattleRequestHandler : DataHandlerBase<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<IDataEventBase> <>9__0_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <HandleRequest>b__0_2(IDataEventBase e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DungeonsFinishBattleRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IDungeonConfig x) { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(IConfigDungeonChapter d) { }

	}


	public DungeonsFinishBattleRequestHandler() { }

	internal static Dictionary<String, ICardLevelProgress> AddExpToCardsForBattle(DungeonsFinishBattleRequest request, IDataRequestContext context, ref bool missionTrigger, bool isNoExp, IGameRandom random, IGameTime time) { }

	protected virtual bool HandleRequest(DungeonsFinishBattleRequest request, IDataRequestContext context) { }

	private bool TriggerMission(DungeonsFinishBattleRequest request, IDataRequestContext context, IGameRandom random, IGameTime time) { }

}

