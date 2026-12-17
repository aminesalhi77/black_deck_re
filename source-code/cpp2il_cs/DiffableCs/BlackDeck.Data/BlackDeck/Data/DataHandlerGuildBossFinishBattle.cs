namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerGuildBossFinishBattle : DataHandlerBase<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, ObscuredString> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal ObscuredString <HandleRequest>b__0_0(string c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public string cardId; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__1(DataModelCard c) { }

	}


	public DataHandlerGuildBossFinishBattle() { }

	private static Dictionary<String, ICardLevelProgress> AddExpToCardsForBattle(DataRequestGuildBossFinishBattle request, IConfigGuildBossDifficulty bossDifficultyConfig, IDataRequestContext context, ref bool missionTrigger, IGameRandom random, IGameTime time) { }

	protected virtual bool HandleRequest(DataRequestGuildBossFinishBattle request, IDataRequestContext context) { }

}

