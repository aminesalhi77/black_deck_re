using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TownHallConfig", menuName = "ScriptableObject/TownHall/TownHallConfig", order = 101)]
public class TownHallConfig : BaseConfig, IConfigTownHall, IAutoConfigurable
{
	[SerializeField]
	private List<TownHallFactionConfig> townHallConfigs;

	[SerializeField]
	private List<TownHallCardClassConfig> townHallCardClassConfigs;

	[SerializeField]
	private List<TownHallCardLevelCapConfig> townHallCardLevelCapConfigs;

	[SerializeField]
	private TownHallCardLevelsCapInfoConfig townHallCardLevelsCapInfoConfig;

	[SerializeField]
	[Space]
	private ConfigEnums.ResourceType cardClassUpgradeResourceType;

	[SerializeField]
	private ConfigEnums.ResourceType cardLevelCapUpgradeResourceType;

	[Space]
	[SerializeField]
	private bool isCardClassLocked;

	[SerializeField]
	private bool isCardLevelCapLocked;

	[SerializeField]
	private bool isCardTraitLocked;

	public IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls => null;

	public IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig => null;

	public IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs => null;

	public bool IsCardClassLocked => false;

	public bool IsCardLevelCapLocked => false;

	public bool IsCardTraitLocked => false;

	public ConfigEnums.ResourceType CardClassUpgradeResourceType => ConfigEnums.ResourceType.Experience;

	public ConfigEnums.ResourceType CardLevelCapUpgradeResourceType => ConfigEnums.ResourceType.Experience;

	public int MaxCardClassLevel => 0;

	public IConfigTownHallFaction GetFactionConfigByLevel(int level)
	{
		return null;
	}

	public IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level)
	{
		return null;
	}

	public int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel)
	{
		return 0;
	}

	public IConfigTownHallCardClass GetCardClassConfigByLevel(int level)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
