using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "ConfigFoil", menuName = "ScriptableObject/ConfigFoil")]
internal class ConfigFoil : BaseConfig, IConfigFoil, IAutoConfigurable
{
	[SerializeField]
	internal ConfigEnums.ResourceType essenceResourceType;

	[SerializeField]
	internal string essenceShopPackCategory;

	[Space]
	[SerializeField]
	internal List<ConfigFoilLevel> configFoilLevels;

	private ConfigFoilLevel?[]? _foilLevelConfigsCache;

	public ConfigEnums.ResourceType EssenceResourceType => ConfigEnums.ResourceType.Experience;

	public string EssenceShopPackCategory => null;

	public IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels => null;

	public int MaxFoilLevel => 0;

	private ConfigFoilLevel?[] FoilLevelConfigsCache => null;

	public IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel)
	{
		return null;
	}

	public bool IsMaxFoilLevel(int foilLevel)
	{
		return false;
	}

	public int CalculateReturnEssenceAmount(ConfigEnums.RarityType rarityType, int foilLevel)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
