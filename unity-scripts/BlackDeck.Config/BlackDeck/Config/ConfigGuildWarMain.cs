using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarMain : IConfigGuildWarMain
{
	[JsonIgnore]
	[SerializeField]
	[FromCsv("$WarCycleTime")]
	internal SerializableDateTimeUtc warCycleTime;

	[FromCsv("WarStartTime")]
	[SerializeField]
	[JsonIgnore]
	internal SerializableDateTimeUtc warStartTime;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("WarEndTime")]
	internal SerializableDateTimeUtc warEndTime;

	[FromCsv("LeaderboardUpdateTime")]
	[SerializeField]
	[JsonIgnore]
	internal SerializableDateTimeUtc leaderboardUpdateTime;

	[JsonIgnore]
	[SerializeField]
	[FromCsv("DailyRewardUpdateTime")]
	internal SerializableDateTimeUtc dailyRewardUpdateTime;

	[JsonProperty("champions")]
	[SerializeField]
	[FromCsv("Champions")]
	internal int champions;

	[JsonProperty("minChampsForWar")]
	[FromCsv("MinChampsForWar")]
	[SerializeField]
	internal int minChampsForWar;

	[JsonProperty("attackCooldown")]
	[SerializeField]
	[FromCsv("AttackCooldown")]
	internal int attackCooldown;

	[JsonProperty("slotPoints")]
	[SerializeField]
	[FromCsv("SlotPoints")]
	internal int slotPoints;

	[SerializeField]
	[JsonProperty("initialPowerDiffPercent")]
	[FromCsv("InitialPowerDiffPercent")]
	internal float initialPowerDiffPercent;

	[JsonProperty("powerDiffExpandStep")]
	[SerializeField]
	[FromCsv("PowerDiffExpandStep")]
	internal float powerDiffExpandStep;

	[JsonProperty("maxPowerDiffPercent")]
	[SerializeField]
	[FromCsv("MaxPowerDiffPercent")]
	internal float maxPowerDiffPercent;

	[JsonProperty("initialActivityDiffPercent")]
	[SerializeField]
	[FromCsv("InitialActivityDiffPercent")]
	internal float initialActivityDiffPercent;

	[JsonProperty("activityDiffExpandStep")]
	[SerializeField]
	[FromCsv("ActivityDiffExpandStep")]
	internal float activityDiffExpandStep;

	[FromCsv("MaxActivityDiffPercent")]
	[SerializeField]
	[JsonProperty("maxActivityDiffPercent")]
	internal float maxActivityDiffPercent;

	[SerializeField]
	[JsonProperty("guildScoreCoefficient")]
	[FromCsv("GuildScoreCoefficient")]
	internal float guildScoreCoefficient;

	[JsonProperty("warCycleTime")]
	public long WarCycleTimeTimestamp => 0L;

	[JsonProperty("warStartTime")]
	public long WarStartTimeTimestamp => 0L;

	[JsonProperty("warEndTime")]
	public long WarEndTimeTimestamp => 0L;

	[JsonProperty("leaderboardUpdateTime")]
	public long LeaderboardUpdateTimeTimestamp => 0L;

	[JsonProperty("dailyRewardUpdateTime")]
	public long DailyRewardUpdateTimeTimestamp => 0L;

	[JsonIgnore]
	public DateTime WarCycleTime => default;

	[JsonIgnore]
	public DateTime WarStartTime => default;

	[JsonIgnore]
	public DateTime WarEndTime => default;

	[JsonIgnore]
	public DateTime LeaderboardUpdateTime => default;

	[JsonIgnore]
	public DateTime DailyRewardUpdateTime => default;

	[JsonIgnore]
	public int Champions => 0;

	[JsonIgnore]
	public int MinChampsForWar => 0;

	[JsonIgnore]
	public int AttackCooldown => 0;

	[JsonIgnore]
	public int SlotPoints => 0;
}
