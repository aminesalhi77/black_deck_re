using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildLevelData : IConfigGuildLevelData
{
	[FromCsv("GuildLevel")]
	[SerializeField]
	internal int guildLevel;

	[FromCsv("Exp")]
	[SerializeField]
	internal int exp;

	[SerializeField]
	internal List<DataLootConfig> rewards;

	public int GuildLevel => 0;

	public int Exp => 0;

	public IReadOnlyList<IDataLootConfig> Rewards => null;

	public ConfigGuildLevelData(List<DataLootConfig> rewards)
	{
	}

	public bool IsValid()
	{
		return false;
	}
}
