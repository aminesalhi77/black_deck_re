using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarLeagueMM
{
	[SerializeField]
	[JsonProperty("league")]
	[FromCsv("$GuildWarLeagueMM")]
	internal ConfigEnums.GuildWarLeague league;

	[JsonProperty("day")]
	[SerializeField]
	[FromCsv("Day")]
	internal int day;

	[JsonProperty("place1")]
	[SerializeField]
	[FromCsv("Place1")]
	internal int place1;

	[JsonProperty("place2")]
	[SerializeField]
	[FromCsv("Place2")]
	internal int place2;
}
