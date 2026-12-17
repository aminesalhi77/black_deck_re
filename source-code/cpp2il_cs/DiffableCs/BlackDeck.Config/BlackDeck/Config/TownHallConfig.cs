namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TownHallConfig", menuName = "ScriptableObject/TownHall/TownHallConfig", order = 101)]
[Nullable(0)]
[NullableContext(1)]
public class TownHallConfig : BaseConfig, IConfigTownHall, IAutoConfigurable
{
	[SerializeField]
	private List<TownHallFactionConfig> townHallConfigs; //Field offset: 0x18
	[SerializeField]
	private List<TownHallCardClassConfig> townHallCardClassConfigs; //Field offset: 0x20
	[SerializeField]
	private List<TownHallCardLevelCapConfig> townHallCardLevelCapConfigs; //Field offset: 0x28
	[SerializeField]
	private TownHallCardLevelsCapInfoConfig townHallCardLevelsCapInfoConfig; //Field offset: 0x30
	[SerializeField]
	[Space]
	private ResourceType cardClassUpgradeResourceType; //Field offset: 0x38
	[SerializeField]
	private ResourceType cardLevelCapUpgradeResourceType; //Field offset: 0x3C
	[SerializeField]
	[Space]
	private bool isCardClassLocked; //Field offset: 0x40
	[SerializeField]
	private bool isCardLevelCapLocked; //Field offset: 0x41
	[SerializeField]
	private bool isCardTraitLocked; //Field offset: 0x42

	public override ResourceType CardClassUpgradeResourceType
	{
		 get { } //Length: 8
	}

	public override ResourceType CardLevelCapUpgradeResourceType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls
	{
		 get { } //Length: 8
	}

	public override bool IsCardClassLocked
	{
		 get { } //Length: 8
	}

	public override bool IsCardLevelCapLocked
	{
		 get { } //Length: 8
	}

	public override bool IsCardTraitLocked
	{
		 get { } //Length: 8
	}

	public override int MaxCardClassLevel
	{
		 get { } //Length: 76
	}

	public override IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs
	{
		 get { } //Length: 8
	}

	public override IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig
	{
		 get { } //Length: 8
	}

	public TownHallConfig() { }

	public override ResourceType get_CardClassUpgradeResourceType() { }

	public override ResourceType get_CardLevelCapUpgradeResourceType() { }

	public override IReadOnlyList<IConfigTownHallFaction> get_ConfigTownHalls() { }

	public override bool get_IsCardClassLocked() { }

	public override bool get_IsCardLevelCapLocked() { }

	public override bool get_IsCardTraitLocked() { }

	public override int get_MaxCardClassLevel() { }

	public override IReadOnlyList<IConfigTownHallCardLevelCap> get_TownHallCardLevelCapConfigs() { }

	public override IConfigTownHallCardLevelsCap get_TownHallCardLevelsCapConfig() { }

	public override IConfigTownHallCardClass GetCardClassConfigByLevel(int level) { }

	public override IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level) { }

	public override int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel) { }

	public override IConfigTownHallFaction GetFactionConfigByLevel(int level) { }

	public override void UpdateConfig(bool strict) { }

}

