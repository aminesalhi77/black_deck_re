namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTownHall
{

	public ResourceType CardClassUpgradeResourceType
	{
		 get { } //Length: 0
	}

	public ResourceType CardLevelCapUpgradeResourceType
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls
	{
		 get { } //Length: 0
	}

	public bool IsCardClassLocked
	{
		 get { } //Length: 0
	}

	public bool IsCardLevelCapLocked
	{
		 get { } //Length: 0
	}

	public bool IsCardTraitLocked
	{
		 get { } //Length: 0
	}

	public int MaxCardClassLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs
	{
		 get { } //Length: 0
	}

	public IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig
	{
		 get { } //Length: 0
	}

	public ResourceType get_CardClassUpgradeResourceType() { }

	public ResourceType get_CardLevelCapUpgradeResourceType() { }

	public IReadOnlyList<IConfigTownHallFaction> get_ConfigTownHalls() { }

	public bool get_IsCardClassLocked() { }

	public bool get_IsCardLevelCapLocked() { }

	public bool get_IsCardTraitLocked() { }

	public int get_MaxCardClassLevel() { }

	public IReadOnlyList<IConfigTownHallCardLevelCap> get_TownHallCardLevelCapConfigs() { }

	public IConfigTownHallCardLevelsCap get_TownHallCardLevelsCapConfig() { }

	public IConfigTownHallCardClass GetCardClassConfigByLevel(int level) { }

	public IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level) { }

	public int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel) { }

	public IConfigTownHallFaction GetFactionConfigByLevel(int level) { }

}

