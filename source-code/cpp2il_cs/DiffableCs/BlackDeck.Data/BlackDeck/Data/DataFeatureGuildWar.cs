namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureGuildWar : DataFeatureBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, Int32> <>9__4_1; //Field offset: 0x8
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, String> <>9__4_2; //Field offset: 0x10
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage", "champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, ValueTuple`2<NetworkGuildWarChampion, Int32>> <>9__4_3; //Field offset: 0x18
		[Nullable(0)]
		public static Func<NetworkGuildWarAction, Boolean> <>9__5_1; //Field offset: 0x20
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, Int32> <>9__5_2; //Field offset: 0x28
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, String> <>9__5_3; //Field offset: 0x30
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"champion", "damage", "champion", "damage"})]
		public static Func<KeyValuePair`2<String, ValueTuple`2<NetworkGuildWarChampion, Int32>>, ValueTuple`2<NetworkGuildWarChampion, Int32>> <>9__5_4; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetGuildWarTopAttackers>b__5_1(NetworkGuildWarAction a) { }

		[NullableContext(0)]
		internal int <GetGuildWarTopAttackers>b__5_2(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

		[NullableContext(0)]
		internal string <GetGuildWarTopAttackers>b__5_3(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

		[NullableContext(0)]
		internal ValueTuple<NetworkGuildWarChampion, Int32> <GetGuildWarTopAttackers>b__5_4(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

		[NullableContext(0)]
		internal int <GetGuildWarTopDefenders>b__4_1(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

		[NullableContext(0)]
		internal string <GetGuildWarTopDefenders>b__4_2(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

		[NullableContext(0)]
		internal ValueTuple<NetworkGuildWarChampion, Int32> <GetGuildWarTopDefenders>b__4_3(KeyValuePair<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public DataFeatureGuildWar <>4__this; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <GenerateDailyReward>b__0(NetworkGuildWarInfo w) { }

		[NullableContext(0)]
		internal bool <GenerateDailyReward>b__1(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public string guildId; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		[NullableContext(0)]
		internal bool <GetActiveChampions>b__0(NetworkGuildWarChampion c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarTopDefenders>b__0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public string guildId; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarTopAttackers>b__0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GetGuildWarActions>b__0(NetworkGuildWarAction a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public string warId; //Field offset: 0x10
		[Nullable(0)]
		public string userId; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <GetChampion>b__0(NetworkGuildWarChampion c) { }

	}


	public DataFeatureGuildWar() { }

	private List<IDataModelItem> GenerateDailyLoot(GuildWarLeague league, GuildWarReward rewardType) { }

	private List<IDataModelItem> GenerateDailyMvpLoot(GuildWarLeague league, bool isAttack, int position) { }

	public IGuildWarDayliReward GenerateDailyReward(string warId, string guildId, NetworkGuildWars guildWars, NetworkGuildWarMetadataLeaderboard currentLeague, NetworkGuildWarMetadataLeaderboard previousLeague) { }

	public IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId, NetworkGuildWars guildWars) { }

	public NetworkGuildWarChampion GetChampion(string warId, string userId, NetworkGuildWars guildWars) { }

	public IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId, NetworkGuildWars guildWars) { }

	public ValueTuple<Int32, Int32> GetGuildWarScore(string warId, string guildId, NetworkGuildWars guildWars) { }

	public Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopAttackers(string warId, string guildId, NetworkGuildWars guildWars) { }

	public Dictionary<String, ValueTuple`2<NetworkGuildWarChampion, Int32>> GetGuildWarTopDefenders(string warId, string guildId, NetworkGuildWars guildWars) { }

}

