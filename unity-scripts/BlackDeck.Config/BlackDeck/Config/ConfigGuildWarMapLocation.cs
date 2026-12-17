using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildWarMapLocation : IConfigGuildWarMapLocation
{
	[JsonProperty("position")]
	[SerializeField]
	[FromCsv("$WarMap")]
	internal ConfigEnums.GuildWarPosition position;

	[SerializeField]
	[FromCsv("Localization")]
	[JsonProperty("localization")]
	internal string localization;

	[JsonProperty("captureBonus")]
	[SerializeField]
	[FromCsv("CaptureBonus")]
	internal int captureBonus;

	[JsonProperty("defenseSlots")]
	[FromCsv("DefenseSlots")]
	[SerializeField]
	internal int defenseSlots;

	[FromCsv("IsGods")]
	[SerializeField]
	[JsonProperty("isGods")]
	internal bool isGods;

	[JsonProperty("prerequisites")]
	[SerializeField]
	[FromCsv("Prerequisites")]
	internal string prerequisites;

	private List<List<ConfigEnums.GuildWarPosition>> _prerequisitesCache;

	[JsonIgnore]
	public ConfigEnums.GuildWarPosition Position => ConfigEnums.GuildWarPosition.None;

	[JsonIgnore]
	public int CaptureBonus => 0;

	[JsonIgnore]
	public int DefenseSlots => 0;

	[JsonIgnore]
	public bool IsGods => false;

	[JsonIgnore]
	public IReadOnlyList<IReadOnlyList<ConfigEnums.GuildWarPosition>> Prerequisites => null;
}
