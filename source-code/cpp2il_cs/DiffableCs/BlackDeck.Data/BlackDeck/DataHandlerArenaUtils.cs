namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
internal static class DataHandlerArenaUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelArenaPlayer, String> <>9__3_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<DataModelArenaPlayer> <>9__6_0; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IPVPFakeCardRarity, Int32> <>9__7_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GenerateBot>b__3_0(DataModelArenaPlayer i) { }

		[NullableContext(0)]
		internal int <GenerateDeck>b__7_1(IPVPFakeCardRarity r) { }

		internal int <ValidateLeaderboard>b__6_0(DataModelArenaPlayer a, DataModelArenaPlayer b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		[Nullable(0)]
		public string randomName; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		[NullableContext(0)]
		internal bool <GenerateName>b__0(string enemy) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public int deckPower; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <GenerateDeck>b__0(IPVPFakeCardRarities f) { }

	}

	private static int _counterBot; //Field offset: 0x0

	private static int ClosestPower(IDataRequestContext context, BigNumber power) { }

	public static DataModelArenaPlayer GenerateBot(IDataRequestContext context, int targetCups, IGameRandom random, string presetDeckJson = null) { }

	public static List<DataModelCard> GenerateDeck(IDataRequestContext context, int playerCups, int targetCups, int deckPower, IGameRandom random) { }

	private static List<DataModelCard> GenerateDeckFromJson(string presetDeckJson) { }

	public static int GenerateDeckPower(IDataRequestContext context, int targetCups) { }

	public static string GenerateName(IReadOnlyList<String> enemies, IReadOnlyList<String> possibleNames, IGameRandom random) { }

	public static Leagues GetLeague(DataPlayer player, IConfig contextConfig) { }

	public static void ValidateLeaderboard(DataPlayer player) { }

}

