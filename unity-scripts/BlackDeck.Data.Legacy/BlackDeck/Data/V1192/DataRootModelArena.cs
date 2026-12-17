using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataRootModelArena
{
	[JsonProperty("Cups")]
	public int Cups;

	[JsonProperty("League")]
	public DataTypes.Leagues League;

	[JsonProperty("Position")]
	public int Position;

	[JsonProperty("IsLeaguesChanged")]
	public bool IsLeaguesChanged;

	[JsonProperty("RankingLeague")]
	public int RankingLeague;

	[JsonProperty("ActiveEnemy")]
	public DataModelArenaPlayer ActiveEnemy;

	[JsonProperty("StartsCount")]
	public int StartsCount;

	[JsonProperty("History")]
	public List<List<string>> History;

	[JsonProperty("WinHistory")]
	public List<string> WinHistory;

	[JsonProperty("UnclaimedRewards")]
	public List<DataTypes.Leagues> UnclaimedRewards;

	[JsonProperty("LastBattleTimestamp")]
	public long LastBattleTimestamp;

	[JsonProperty("ListId")]
	public string ListId;

	[JsonProperty("cml")]
	public Dictionary<int, int> CompletedMissionsLeagues;

	[JsonProperty("umr")]
	public Dictionary<int, int> UnclaimedMissionsRewards;

	[JsonIgnore]
	public List<DataModelArenaPlayer> Enemies;

	[JsonIgnore]
	internal List<DataModelArenaPlayer> Leaderboard;
}
