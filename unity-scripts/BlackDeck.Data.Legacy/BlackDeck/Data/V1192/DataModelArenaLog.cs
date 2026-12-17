using System;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelArenaLog
{
	[JsonProperty("Type")]
	internal DataArenaLogType Type;

	[JsonProperty("IsWin")]
	internal bool IsWin;

	[JsonProperty("CupsDelta")]
	internal int CupsDelta;

	[JsonProperty("Enemy")]
	internal DataModelArenaPlayer Enemy;

	[JsonProperty("Time")]
	internal long Time;
}
