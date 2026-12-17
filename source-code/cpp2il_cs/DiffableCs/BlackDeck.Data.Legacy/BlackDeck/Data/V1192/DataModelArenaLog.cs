namespace BlackDeck.Data.V1192;

public sealed class DataModelArenaLog
{
	[JsonProperty("Type")]
	internal DataArenaLogType Type; //Field offset: 0x10
	[JsonProperty("IsWin")]
	internal bool IsWin; //Field offset: 0x14
	[JsonProperty("CupsDelta")]
	internal int CupsDelta; //Field offset: 0x18
	[JsonProperty("Enemy")]
	[Nullable(1)]
	internal DataModelArenaPlayer Enemy; //Field offset: 0x20
	[JsonProperty("Time")]
	internal long Time; //Field offset: 0x28

	public DataModelArenaLog() { }

}

