using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarLeague : IConfigGuildWarLeague
{
	[JsonProperty("league")]
	[FromCsv("$GuildWarLeague")]
	[SerializeField]
	internal ConfigEnums.GuildWarLeague league;

	[FromCsv("GuildCount")]
	[SerializeField]
	[JsonProperty("guildCount")]
	internal int guildCount;

	[FromCsv("PromotionCount")]
	[JsonProperty("promotionCount")]
	[SerializeField]
	internal int promotionCount;

	[SerializeField]
	[FromCsv("DemotionCount")]
	[JsonProperty("demotionCount")]
	internal int demotionCount;

	[JsonProperty("pointsMultiplier")]
	[SerializeField]
	[FromCsv("PointsMultiplier")]
	internal int pointsMultiplier;

	[JsonIgnore]
	public ConfigEnums.GuildWarLeague League => ConfigEnums.GuildWarLeague.None;

	[JsonIgnore]
	public int GuildCount => 0;

	[JsonIgnore]
	public int PromotionCount => 0;

	[JsonIgnore]
	public int DemotionCount => 0;

	[JsonIgnore]
	public int PointsMultiplier => 0;
}
