namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataBattleUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public string dungeonID; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <DungeonsStartBattle>b__0(IDungeonConfig x) { }

		[NullableContext(0)]
		internal bool <DungeonsStartBattle>b__1(IConfigDungeonChapter d) { }

	}


	public static List<DataModelItem> CampaignStartBattle(IDataRequestContext context, int difficulty, int level, bool useStamina, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

	public static List<DataModelItem> DungeonsStartBattle(IDataRequestContext context, string dungeonID, int dungeonLevel, int battlesCounter, List<IDataEventBase> events, IGameRandom random, IGameTime time) { }

}

