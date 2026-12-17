namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildWarMain : IConfigGuildWarMain
{
	[FromCsv("$WarCycleTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc warCycleTime; //Field offset: 0x10
	[FromCsv("WarStartTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc warStartTime; //Field offset: 0x18
	[FromCsv("WarEndTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc warEndTime; //Field offset: 0x20
	[FromCsv("LeaderboardUpdateTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc leaderboardUpdateTime; //Field offset: 0x28
	[FromCsv("DailyRewardUpdateTime")]
	[JsonIgnore]
	[SerializeField]
	internal SerializableDateTimeUtc dailyRewardUpdateTime; //Field offset: 0x30
	[FromCsv("Champions")]
	[JsonProperty("champions")]
	[SerializeField]
	internal int champions; //Field offset: 0x38
	[FromCsv("MinChampsForWar")]
	[JsonProperty("minChampsForWar")]
	[SerializeField]
	internal int minChampsForWar; //Field offset: 0x3C
	[FromCsv("AttackCooldown")]
	[JsonProperty("attackCooldown")]
	[SerializeField]
	internal int attackCooldown; //Field offset: 0x40
	[FromCsv("SlotPoints")]
	[JsonProperty("slotPoints")]
	[SerializeField]
	internal int slotPoints; //Field offset: 0x44
	[FromCsv("InitialPowerDiffPercent")]
	[JsonProperty("initialPowerDiffPercent")]
	[SerializeField]
	internal float initialPowerDiffPercent; //Field offset: 0x48
	[FromCsv("PowerDiffExpandStep")]
	[JsonProperty("powerDiffExpandStep")]
	[SerializeField]
	internal float powerDiffExpandStep; //Field offset: 0x4C
	[FromCsv("MaxPowerDiffPercent")]
	[JsonProperty("maxPowerDiffPercent")]
	[SerializeField]
	internal float maxPowerDiffPercent; //Field offset: 0x50
	[FromCsv("InitialActivityDiffPercent")]
	[JsonProperty("initialActivityDiffPercent")]
	[SerializeField]
	internal float initialActivityDiffPercent; //Field offset: 0x54
	[FromCsv("ActivityDiffExpandStep")]
	[JsonProperty("activityDiffExpandStep")]
	[SerializeField]
	internal float activityDiffExpandStep; //Field offset: 0x58
	[FromCsv("MaxActivityDiffPercent")]
	[JsonProperty("maxActivityDiffPercent")]
	[SerializeField]
	internal float maxActivityDiffPercent; //Field offset: 0x5C
	[FromCsv("GuildScoreCoefficient")]
	[JsonProperty("guildScoreCoefficient")]
	[SerializeField]
	internal float guildScoreCoefficient; //Field offset: 0x60

	[JsonIgnore]
	public override int AttackCooldown
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int Champions
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override DateTime DailyRewardUpdateTime
	{
		 get { } //Length: 28
	}

	[JsonProperty("dailyRewardUpdateTime")]
	public long DailyRewardUpdateTimeTimestamp
	{
		 get { } //Length: 104
	}

	[JsonIgnore]
	public override DateTime LeaderboardUpdateTime
	{
		 get { } //Length: 28
	}

	[JsonProperty("leaderboardUpdateTime")]
	public long LeaderboardUpdateTimeTimestamp
	{
		 get { } //Length: 104
	}

	[JsonIgnore]
	public override int MinChampsForWar
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override int SlotPoints
	{
		 get { } //Length: 8
	}

	[JsonIgnore]
	public override DateTime WarCycleTime
	{
		 get { } //Length: 28
	}

	[JsonProperty("warCycleTime")]
	public long WarCycleTimeTimestamp
	{
		 get { } //Length: 104
	}

	[JsonIgnore]
	public override DateTime WarEndTime
	{
		 get { } //Length: 28
	}

	[JsonProperty("warEndTime")]
	public long WarEndTimeTimestamp
	{
		 get { } //Length: 104
	}

	[JsonIgnore]
	public override DateTime WarStartTime
	{
		 get { } //Length: 28
	}

	[JsonProperty("warStartTime")]
	public long WarStartTimeTimestamp
	{
		 get { } //Length: 104
	}

	public ConfigGuildWarMain() { }

	public override int get_AttackCooldown() { }

	public override int get_Champions() { }

	public override DateTime get_DailyRewardUpdateTime() { }

	public long get_DailyRewardUpdateTimeTimestamp() { }

	public override DateTime get_LeaderboardUpdateTime() { }

	public long get_LeaderboardUpdateTimeTimestamp() { }

	public override int get_MinChampsForWar() { }

	public override int get_SlotPoints() { }

	public override DateTime get_WarCycleTime() { }

	public long get_WarCycleTimeTimestamp() { }

	public override DateTime get_WarEndTime() { }

	public long get_WarEndTimeTimestamp() { }

	public override DateTime get_WarStartTime() { }

	public long get_WarStartTimeTimestamp() { }

}

