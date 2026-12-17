using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkGuildWarMetadataLeaderboard
{
	[JsonProperty("position")]
	private int position;

	[JsonProperty("league")]
	private int league;

	[JsonProperty("is_up")]
	private bool isUp;

	[JsonProperty("is_down")]
	private bool isDown;

	[JsonProperty("is_stay")]
	private bool isStay;

	[JsonProperty("week")]
	private int week;

	[JsonProperty("points")]
	private int points;

	[JsonIgnore]
	public int Position => 0;

	[JsonIgnore]
	public ConfigEnums.GuildWarLeague League => ConfigEnums.GuildWarLeague.None;

	[JsonIgnore]
	public bool IsUp => false;

	[JsonIgnore]
	public bool IsDown => false;

	[JsonIgnore]
	public bool IsStay => false;

	[JsonIgnore]
	public int Week => 0;

	[JsonIgnore]
	public int Points => 0;

	public override bool Equals(object obj)
	{
		return false;
	}

	public void UpdateGuildWardLeaderboard(NetworkGuildWarMetadataLeaderboard leaderboard)
	{
	}
}
