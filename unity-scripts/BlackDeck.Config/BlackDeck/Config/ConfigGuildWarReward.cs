using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarReward : IConfigGuildWarReward
{
	[FromCsv("$Rewards")]
	[SerializeField]
	[JsonProperty("reward")]
	internal ConfigEnums.GuildWarReward reward;

	[FromCsv("League")]
	[JsonProperty("league")]
	[SerializeField]
	internal ConfigEnums.GuildWarLeague league;

	[JsonProperty("minPosition")]
	[SerializeField]
	[FromCsv("MinPosition")]
	internal int minPosition;

	[JsonProperty("maxPosition")]
	[FromCsv("MaxPosition")]
	[SerializeField]
	internal int maxPosition;

	[JsonProperty("loot")]
	[SerializeField]
	internal List<DataLootConfig> loot;

	[JsonIgnore]
	public ConfigEnums.GuildWarReward Reward => ConfigEnums.GuildWarReward.None;

	[JsonIgnore]
	public ConfigEnums.GuildWarLeague League => ConfigEnums.GuildWarLeague.None;

	[JsonIgnore]
	public int MinPosition => 0;

	[JsonIgnore]
	public int MaxPosition => 0;

	[JsonIgnore]
	public IReadOnlyList<IDataLootConfig> Loot => null;
}
