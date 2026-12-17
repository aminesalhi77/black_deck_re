using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTownHall
{
	IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls { get; }

	bool IsCardClassLocked { get; }

	bool IsCardLevelCapLocked { get; }

	bool IsCardTraitLocked { get; }

	ConfigEnums.ResourceType CardClassUpgradeResourceType { get; }

	int MaxCardClassLevel { get; }

	IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig { get; }

	IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs { get; }

	ConfigEnums.ResourceType CardLevelCapUpgradeResourceType { get; }

	IConfigTownHallFaction GetFactionConfigByLevel(int level);

	IConfigTownHallCardClass GetCardClassConfigByLevel(int level);

	int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel);

	IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level);
}
