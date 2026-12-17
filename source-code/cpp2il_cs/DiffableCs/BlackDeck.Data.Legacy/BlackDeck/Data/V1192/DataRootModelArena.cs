namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataRootModelArena
{
	[JsonProperty("Cups")]
	public int Cups; //Field offset: 0x10
	[JsonProperty("League")]
	public Leagues League; //Field offset: 0x14
	[JsonProperty("Position")]
	public int Position; //Field offset: 0x18
	[JsonProperty("IsLeaguesChanged")]
	public bool IsLeaguesChanged; //Field offset: 0x1C
	[JsonProperty("RankingLeague")]
	public int RankingLeague; //Field offset: 0x20
	[JsonProperty("ActiveEnemy")]
	public DataModelArenaPlayer ActiveEnemy; //Field offset: 0x28
	[JsonProperty("StartsCount")]
	public int StartsCount; //Field offset: 0x30
	[JsonProperty("History")]
	public List<List`1<String>> History; //Field offset: 0x38
	[JsonProperty("WinHistory")]
	public List<String> WinHistory; //Field offset: 0x40
	[JsonProperty("UnclaimedRewards")]
	public List<Leagues> UnclaimedRewards; //Field offset: 0x48
	[JsonProperty("LastBattleTimestamp")]
	public long LastBattleTimestamp; //Field offset: 0x50
	[JsonProperty("ListId")]
	public string ListId; //Field offset: 0x58
	[JsonProperty("cml")]
	public Dictionary<Int32, Int32> CompletedMissionsLeagues; //Field offset: 0x60
	[JsonProperty("umr")]
	public Dictionary<Int32, Int32> UnclaimedMissionsRewards; //Field offset: 0x68
	[JsonIgnore]
	public List<DataModelArenaPlayer> Enemies; //Field offset: 0x70
	[JsonIgnore]
	internal List<DataModelArenaPlayer> Leaderboard; //Field offset: 0x78

	public DataRootModelArena() { }

}

