namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildWar", menuName = "ScriptableObject/Guilds/ConfigGuildWar", order = 104)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildWar : BaseConfig, IConfigGuildWar, IConfigServer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public GuildWarReward rewardType; //Field offset: 0x10
		public GuildWarLeague league; //Field offset: 0x14

		public <>c__DisplayClass56_0() { }

		[NullableContext(0)]
		internal bool <GetGuildDailyLootConfig>b__0(ConfigGuildWarReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public GuildWarReward rewardType; //Field offset: 0x10
		public GuildWarLeague league; //Field offset: 0x14
		public int position; //Field offset: 0x18

		public <>c__DisplayClass57_0() { }

		[NullableContext(0)]
		internal bool <GetGuildDailyMvpLootConfig>b__0(ConfigGuildWarReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public GuildWarLeague league; //Field offset: 0x10

		public <>c__DisplayClass58_0() { }

		internal bool <GetGuildWeeklyRewardConfig>b__0(ConfigGuildWarReward r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass60_0
	{
		public GuildWarLeague league; //Field offset: 0x10

		public <>c__DisplayClass60_0() { }

		[NullableContext(0)]
		internal bool <GetLeagueConfig>b__0(ConfigGuildWarLeague l) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public GuildWarReward rewardType; //Field offset: 0x10
		public GuildWarLeague league; //Field offset: 0x14

		public <>c__DisplayClass61_0() { }

		internal bool <GetMvpRewardConfig>b__0(ConfigGuildWarReward r) { }

	}

	[JsonProperty("main")]
	[SerializeField]
	internal ConfigGuildWarMain main; //Field offset: 0x18
	[JsonProperty("leagues")]
	[SerializeField]
	internal List<ConfigGuildWarLeague> leagues; //Field offset: 0x20
	[JsonProperty("rewards")]
	[SerializeField]
	internal List<ConfigGuildWarReward> rewards; //Field offset: 0x28
	[JsonProperty("locations")]
	[SerializeField]
	internal List<ConfigGuildWarMapLocation> locations; //Field offset: 0x30
	[JsonProperty("mm_leagues")]
	[SerializeField]
	internal List<ConfigGuildWarLeagueMM> leaguesMM; //Field offset: 0x38
	[JsonIgnore]
	[SerializeField]
	internal Color winColor; //Field offset: 0x40
	[JsonIgnore]
	[SerializeField]
	internal Color lossColor; //Field offset: 0x50
	[JsonIgnore]
	[SerializeField]
	internal Color drawColor; //Field offset: 0x60
	[JsonIgnore]
	[SerializeField]
	[Space]
	internal int totalDaysInSeason; //Field offset: 0x70
	[JsonIgnore]
	[SerializeField]
	internal int maxSeasonsCount; //Field offset: 0x74
	[JsonIgnore]
	[SerializeField]
	internal int minDaysForSeasonReward; //Field offset: 0x78
	[JsonIgnore]
	[SerializeField]
	internal int energyCost; //Field offset: 0x7C
	[JsonIgnore]
	[SerializeField]
	internal int mvpPlacesCount; //Field offset: 0x80
	[JsonIgnore]
	[SerializeField]
	internal bool isForceTwoDecks; //Field offset: 0x84
	[JsonIgnore]
	[SerializeField]
	internal bool isLockPreviousWeekTab; //Field offset: 0x85
	[JsonProperty("maxAttacksCount")]
	[SerializeField]
	internal int maxAttacksCount; //Field offset: 0x88
	private string _winColorHex; //Field offset: 0x90
	private string _loseColorHex; //Field offset: 0x98
	private Dictionary<GuildWarPosition, IConfigGuildWarMapLocation> _locationsCache; //Field offset: 0xA0

	[JsonIgnore]
	public override Color DrawColor
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	public override int EnergyCost
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsForceTwoDecks
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override bool IsLockPreviousWeekTab
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigGuildWarLeague> Leagues
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigGuildWarMapLocation> Locations
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override Color LossColor
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	public override string LossColorHex
	{
		 get { } //Length: 80
	}

	[JsonIgnore]
	public override IConfigGuildWarMain Main
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MaxAttacksCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MaxSeasonsCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MinDaysForSeasonReward
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int MvpPlacesCount
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override IReadOnlyList<IConfigGuildWarReward> Rewards
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int TotalDaysInSeason
	{
		 get { } //Length: 8
	}

	[JsonProperty("totalPoints")]
	public int TotalPoints
	{
		 get { } //Length: 368
	}

	[JsonIgnore]
	public override Color WinColor
	{
		 get { } //Length: 12
	}

	[JsonIgnore]
	public override string WinColorHex
	{
		 get { } //Length: 80
	}

	public ConfigGuildWar() { }

	public override Color get_DrawColor() { }

	public override int get_EnergyCost() { }

	public override bool get_IsForceTwoDecks() { }

	public override bool get_IsLockPreviousWeekTab() { }

	public override IReadOnlyList<IConfigGuildWarLeague> get_Leagues() { }

	public override IReadOnlyList<IConfigGuildWarMapLocation> get_Locations() { }

	public override Color get_LossColor() { }

	public override string get_LossColorHex() { }

	public override IConfigGuildWarMain get_Main() { }

	public override int get_MaxAttacksCount() { }

	public override int get_MaxSeasonsCount() { }

	public override int get_MinDaysForSeasonReward() { }

	public override int get_MvpPlacesCount() { }

	public override IReadOnlyList<IConfigGuildWarReward> get_Rewards() { }

	public override int get_TotalDaysInSeason() { }

	public int get_TotalPoints() { }

	public override Color get_WinColor() { }

	public override string get_WinColorHex() { }

	public override IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(GuildWarLeague league, GuildWarReward rewardType) { }

	public override IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(GuildWarLeague league, bool isAttack, int position) { }

	public override IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(GuildWarLeague league, int position) { }

	public override IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(GuildWarLeague league) { }

	public override IConfigGuildWarLeague GetLeagueConfig(GuildWarLeague league) { }

	public override string GetLeagueSpriteName(GuildWarLeague league) { }

	public override IConfigGuildWarMapLocation GetMapLocation(GuildWarPosition position) { }

	public override IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(GuildWarLeague league, GuildWarReward rewardType) { }

	public override JToken GetServerJson() { }

}

