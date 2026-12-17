using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildLevel", menuName = "ScriptableObject/Guilds/ConfigGuildLevel", order = 103)]
public class ConfigGuildLevel : BaseConfig, IConfigGuildLevel, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigGuildLevelData> configGuildLevelDatas;

	public IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas => null;

	public int GetGuildLevel(int currentExp)
	{
		return 0;
	}

	public int GetCurrentLevelExp(int currentLevel)
	{
		return 0;
	}

	public bool IsMaxGuildLevel(int currentLevel)
	{
		return false;
	}

	public int GetNextLevelExp(int currentLevel)
	{
		return 0;
	}

	public int GetMaxExp()
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
