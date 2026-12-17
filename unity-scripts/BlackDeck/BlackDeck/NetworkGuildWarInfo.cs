using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWarInfo
{
	[JsonProperty("war_id")]
	private string warId;

	[JsonProperty("date_start")]
	private long dataStart;

	[JsonProperty("date_end")]
	private long dataEnd;

	[JsonProperty("guild_id_0")]
	private string guildId0;

	[JsonProperty("guild_id_1")]
	private string guildId1;

	[JsonProperty("guild_score_factor_1")]
	private float guildScoreFactor1;

	[JsonProperty("week")]
	private int week;

	[JsonIgnore]
	private DateTime _startTime;

	[JsonIgnore]
	private DateTime _endTime;

	[JsonIgnore]
	public string WarId => null;

	[JsonIgnore]
	public DateTime StartTime => default;

	[JsonIgnore]
	public DateTime EndTime => default;

	[JsonIgnore]
	public string GuildId0 => null;

	[JsonIgnore]
	public string GuildId1 => null;

	[JsonIgnore]
	public float GuildScoreFactor1 => 0f;

	[JsonIgnore]
	public int Week => 0;

	public void UpdateWarInfo(NetworkGuildWarInfo other)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public void Validate()
	{
	}
}
