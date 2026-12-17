using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildBossDifficultyUserAttackedLast
{
	[JsonProperty("UserId")]
	private string userId;

	[JsonProperty("Time")]
	private long time;

	[JsonIgnore]
	public string UserId => null;

	[JsonIgnore]
	public long Time => 0L;
}
