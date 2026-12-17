namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MainConfig", menuName = "ScriptableObject/Configs/MainConfig", order = 0)]
[Nullable(0)]
[NullableContext(1)]
internal class MainConfig : BaseConfig, IConfigMain
{
	[Header("Playfab")]
	[SerializeField]
	public int maxPackageSize; //Field offset: 0x18
	[SerializeField]
	public int maxPackageSizeNakama; //Field offset: 0x1C
	[SerializeField]
	public int syncDelayPassive; //Field offset: 0x20
	[SerializeField]
	public int syncDelayActive; //Field offset: 0x24
	[SerializeField]
	public int deckSyncDelay; //Field offset: 0x28
	[SerializeField]
	public bool activeOnPay; //Field offset: 0x2C
	[SerializeField]
	public bool activeOnLink; //Field offset: 0x2D
	[SerializeField]
	public bool activeOnArena; //Field offset: 0x2E
	[Header("Base")]
	[SerializeField]
	private List<String> units; //Field offset: 0x30
	[Header("Redirect")]
	[SerializeField]
	private List<DataRedirect> redirectsData; //Field offset: 0x38
	[Header("Data")]
	[SerializeField]
	private List<ResourceType> possibleLootArena; //Field offset: 0x40
	[SerializeField]
	private List<ResourceType> possibleLootDungeons; //Field offset: 0x48
	[SerializeField]
	private List<String> possibleLootDungeonsCustom; //Field offset: 0x50
	[SerializeField]
	private List<String> possibleLootTowerCustom; //Field offset: 0x58
	[Header("Parameters")]
	[SerializeField]
	private bool useLegacyGetProfileLogic; //Field offset: 0x60
	[SerializeField]
	[Space]
	private int changeNamePrice; //Field offset: 0x64
	[SerializeField]
	private int minNameCharacters; //Field offset: 0x68
	[SerializeField]
	private int maxNameCharacters; //Field offset: 0x6C
	[SerializeField]
	[Space]
	private int startCoins; //Field offset: 0x70
	[SerializeField]
	private int skipCraftGems; //Field offset: 0x74
	[SerializeField]
	[Space]
	private float towerCloseDelay; //Field offset: 0x78
	[SerializeField]
	private float towerSkipDelay; //Field offset: 0x7C
	[SerializeField]
	[Space]
	private float maxDynamicPowerShift; //Field offset: 0x80
	[SerializeField]
	[Space]
	private float strengthMultiplier; //Field offset: 0x84
	[SerializeField]
	private float strengthMultiplierEpic; //Field offset: 0x88
	[SerializeField]
	private float strengthMultiplierLegendary; //Field offset: 0x8C
	[SerializeField]
	[Space]
	private bool staminaCanOverflow; //Field offset: 0x90
	[SerializeField]
	private int staminaRegenBaseValue; //Field offset: 0x94
	[SerializeField]
	[Space]
	private int staminaArenaRegenBaseValue; //Field offset: 0x98
	[SerializeField]
	private int commonChipRegenBaseValue; //Field offset: 0x9C
	[SerializeField]
	private int towerStaminaRegenBaseValue; //Field offset: 0xA0
	[SerializeField]
	private int arenaFreeRefreshBaseValue; //Field offset: 0xA4
	[SerializeField]
	private int fortuneSpinRefreshBaseValue; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private int maxUnitsSlots; //Field offset: 0xAC
	[SerializeField]
	private int maxHeroesSlots; //Field offset: 0xB0
	[SerializeField]
	[Space]
	private int autoplayAvailableStartChapter; //Field offset: 0xB4
	[SerializeField]
	[Space]
	private int regenerationSkipTicketsCount; //Field offset: 0xB8
	[SerializeField]
	[Space]
	private float xpBoostProc; //Field offset: 0xBC
	[SerializeField]
	private int maxStaminaArena; //Field offset: 0xC0
	[SerializeField]
	private DataPrice towerPriceData; //Field offset: 0xC8
	[SerializeField]
	[Space]
	private int activeDaysHistoryLength; //Field offset: 0xD0
	[SerializeField]
	private int maxDungeonsAllEnergy; //Field offset: 0xD4
	[SerializeField]
	private int maxDungeonsFactionEnergy; //Field offset: 0xD8
	[Header("Modifiers")]
	[SerializeField]
	private float modifierA; //Field offset: 0xDC
	[SerializeField]
	private float modifierB; //Field offset: 0xE0
	[SerializeField]
	private float modifierC; //Field offset: 0xE4
	[SerializeField]
	[Space]
	private float evolutionRatio; //Field offset: 0xE8
	[Header("Support mail")]
	[SerializeField]
	private string supportMail; //Field offset: 0xF0
	[SerializeField]
	private string subjectMail; //Field offset: 0xF8
	[Header("Colors")]
	[SerializeField]
	private Color whiteColor; //Field offset: 0x100
	[SerializeField]
	private Color greenColor; //Field offset: 0x110
	[SerializeField]
	private Color redColor; //Field offset: 0x120
	[SerializeField]
	private Color blackColor; //Field offset: 0x130
	[SerializeField]
	private Color yellowColor; //Field offset: 0x140
	[SerializeField]
	private Color violetColor; //Field offset: 0x150
	[SerializeField]
	[Space]
	private Color missionOpenColor; //Field offset: 0x160
	[SerializeField]
	private Color missionCompleteColor; //Field offset: 0x170
	[SerializeField]
	private Color missionPreview; //Field offset: 0x180
	[SerializeField]
	[Space]
	private Color defaultAbilityColor; //Field offset: 0x190
	[SerializeField]
	private Color epicAbilityColor; //Field offset: 0x1A0
	[SerializeField]
	private Color legendaryAbilityColor; //Field offset: 0x1B0
	[SerializeField]
	private Color foilAbilityColor; //Field offset: 0x1C0
	[SerializeField]
	[Space]
	private List<Color> rarityColors; //Field offset: 0x1D0
	[Header("CardInfo Active Page")]
	[SerializeField]
	private CardInfoPage codexWindow; //Field offset: 0x1D8
	[SerializeField]
	private CardInfoPage summonWindow; //Field offset: 0x1DC
	[SerializeField]
	private CardInfoPage liveOpsRewardWindow; //Field offset: 0x1E0
	[SerializeField]
	private CardInfoPage offerWindow; //Field offset: 0x1E4
	[SerializeField]
	private CardInfoPage fragmentWindow; //Field offset: 0x1E8
	[SerializeField]
	private CardInfoPage possibleLoot; //Field offset: 0x1EC
	[SerializeField]
	private CardInfoPage receivedLoot; //Field offset: 0x1F0
	[SerializeField]
	private CardInfoPage summonResult; //Field offset: 0x1F4
	[SerializeField]
	private CardInfoPage guildWindow; //Field offset: 0x1F8
	[SerializeField]
	private List<GroupUpdateTime> groupUpdateTimes; //Field offset: 0x200
	private Dictionary<String, DateTime> _groupUpdateTimes; //Field offset: 0x208

	public override int ActiveDaysHistoryLength
	{
		 get { } //Length: 8
	}

	public override bool ActiveOnArena
	{
		 get { } //Length: 8
	}

	public override bool ActiveOnLink
	{
		 get { } //Length: 8
	}

	public override bool ActiveOnPay
	{
		 get { } //Length: 8
	}

	public override int ArenaFreeRefreshBaseValue
	{
		 get { } //Length: 8
	}

	public override int AutoplayAvailableStartChapter
	{
		 get { } //Length: 8
	}

	public override int ChangeNamePrice
	{
		 get { } //Length: 8
	}

	public override CardInfoPage CodexWindow
	{
		 get { } //Length: 8
	}

	public override int DeckSyncDelay
	{
		 get { } //Length: 8
	}

	public override float EvolutionRatio
	{
		 get { } //Length: 8
	}

	public override int FortuneSpinRefreshBaseValue
	{
		 get { } //Length: 8
	}

	public override CardInfoPage FragmentWindow
	{
		 get { } //Length: 8
	}

	public override int FreeCommonChipRegenBaseValue
	{
		 get { } //Length: 8
	}

	public override CardInfoPage GuildWindow
	{
		 get { } //Length: 8
	}

	public override CardInfoPage LiveOpsRewardWindow
	{
		 get { } //Length: 8
	}

	public override int MaxDungeonsAllEnergy
	{
		 get { } //Length: 8
	}

	public override int MaxDungeonsFactionEnergy
	{
		 get { } //Length: 8
	}

	public override float MaxDynamicPowerShift
	{
		 get { } //Length: 8
	}

	public override int MaxHeroesSlots
	{
		 get { } //Length: 8
	}

	public override int MaxNameCharacters
	{
		 get { } //Length: 8
	}

	public int MaxPackageSize
	{
		 get { } //Length: 8
	}

	public int MaxPackageSizeNakama
	{
		 get { } //Length: 8
	}

	public override int MaxStaminaArena
	{
		 get { } //Length: 8
	}

	public override int MaxUnitsSlots
	{
		 get { } //Length: 8
	}

	public override int MinNameCharacters
	{
		 get { } //Length: 8
	}

	public override Color MissionCompleteColor
	{
		 get { } //Length: 20
	}

	public override Color MissionOpenColor
	{
		 get { } //Length: 20
	}

	public override Color MissionPreview
	{
		 get { } //Length: 20
	}

	public override float ModifierA
	{
		 get { } //Length: 8
	}

	public override float ModifierB
	{
		 get { } //Length: 8
	}

	public override float ModifierC
	{
		 get { } //Length: 8
	}

	public override CardInfoPage OfferWindow
	{
		 get { } //Length: 8
	}

	public override CardInfoPage PossibleLoot
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ResourceType> PossibleLootArena
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ResourceType> PossibleLootDungeons
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> PossibleLootDungeonsCustom
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> PossibleLootTowerCustom
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<Color> RarityColors
	{
		 get { } //Length: 8
	}

	public override CardInfoPage ReceivedLoot
	{
		 get { } //Length: 8
	}

	public override int RegenerationSkipTicketsCount
	{
		 get { } //Length: 8
	}

	public override int SkipCraftGems
	{
		 get { } //Length: 8
	}

	public override int StaminaArenaRegenBaseValue
	{
		 get { } //Length: 8
	}

	public override bool StaminaCanOverflow
	{
		 get { } //Length: 8
	}

	public override int StaminaRegenBaseValue
	{
		 get { } //Length: 8
	}

	public override int StartCoins
	{
		 get { } //Length: 8
	}

	public override float StrengthMultiplier
	{
		 get { } //Length: 8
	}

	public override float StrengthMultiplierEpic
	{
		 get { } //Length: 8
	}

	public override float StrengthMultiplierLegendary
	{
		 get { } //Length: 8
	}

	public override string SubjectMail
	{
		 get { } //Length: 8
	}

	public override CardInfoPage SummonResult
	{
		 get { } //Length: 8
	}

	public override CardInfoPage SummonWindow
	{
		 get { } //Length: 8
	}

	public override string SupportMail
	{
		 get { } //Length: 8
	}

	public override float TowerCloseDelay
	{
		 get { } //Length: 8
	}

	public override IDataPrice TowerPriceData
	{
		 get { } //Length: 8
	}

	public override float TowerSkipDelay
	{
		 get { } //Length: 8
	}

	public override int TowerStaminaRegenBaseValue
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<String> Units
	{
		 get { } //Length: 80
	}

	public override bool UseLegacyGetProfileLogic
	{
		 get { } //Length: 8
	}

	public override float XPBoostProc
	{
		 get { } //Length: 8
	}

	public MainConfig() { }

	public override int get_ActiveDaysHistoryLength() { }

	public override bool get_ActiveOnArena() { }

	public override bool get_ActiveOnLink() { }

	public override bool get_ActiveOnPay() { }

	public override int get_ArenaFreeRefreshBaseValue() { }

	public override int get_AutoplayAvailableStartChapter() { }

	public override int get_ChangeNamePrice() { }

	public override CardInfoPage get_CodexWindow() { }

	public override int get_DeckSyncDelay() { }

	public override float get_EvolutionRatio() { }

	public override int get_FortuneSpinRefreshBaseValue() { }

	public override CardInfoPage get_FragmentWindow() { }

	public override int get_FreeCommonChipRegenBaseValue() { }

	public override CardInfoPage get_GuildWindow() { }

	public override CardInfoPage get_LiveOpsRewardWindow() { }

	public override int get_MaxDungeonsAllEnergy() { }

	public override int get_MaxDungeonsFactionEnergy() { }

	public override float get_MaxDynamicPowerShift() { }

	public override int get_MaxHeroesSlots() { }

	public override int get_MaxNameCharacters() { }

	public int get_MaxPackageSize() { }

	public int get_MaxPackageSizeNakama() { }

	public override int get_MaxStaminaArena() { }

	public override int get_MaxUnitsSlots() { }

	public override int get_MinNameCharacters() { }

	public override Color get_MissionCompleteColor() { }

	public override Color get_MissionOpenColor() { }

	public override Color get_MissionPreview() { }

	public override float get_ModifierA() { }

	public override float get_ModifierB() { }

	public override float get_ModifierC() { }

	public override CardInfoPage get_OfferWindow() { }

	public override CardInfoPage get_PossibleLoot() { }

	public override IReadOnlyList<ResourceType> get_PossibleLootArena() { }

	public override IReadOnlyList<ResourceType> get_PossibleLootDungeons() { }

	public override IReadOnlyList<String> get_PossibleLootDungeonsCustom() { }

	public override IReadOnlyList<String> get_PossibleLootTowerCustom() { }

	public override IReadOnlyList<Color> get_RarityColors() { }

	public override CardInfoPage get_ReceivedLoot() { }

	public override int get_RegenerationSkipTicketsCount() { }

	public override int get_SkipCraftGems() { }

	public override int get_StaminaArenaRegenBaseValue() { }

	public override bool get_StaminaCanOverflow() { }

	public override int get_StaminaRegenBaseValue() { }

	public override int get_StartCoins() { }

	public override float get_StrengthMultiplier() { }

	public override float get_StrengthMultiplierEpic() { }

	public override float get_StrengthMultiplierLegendary() { }

	public override string get_SubjectMail() { }

	public override CardInfoPage get_SummonResult() { }

	public override CardInfoPage get_SummonWindow() { }

	public override string get_SupportMail() { }

	public override float get_TowerCloseDelay() { }

	public override IDataPrice get_TowerPriceData() { }

	public override float get_TowerSkipDelay() { }

	public override int get_TowerStaminaRegenBaseValue() { }

	public override IReadOnlyList<String> get_Units() { }

	public override bool get_UseLegacyGetProfileLogic() { }

	public override float get_XPBoostProc() { }

	public override Color GetColor(ColorType colorType) { }

	public override DateTime GetGroupUpdateTime(string tag) { }

	public override Color GetSkillColor(AbilityRarityType abilityRarityType) { }

	public override IDataRedirect RedirectData(RedirectZone zone) { }

}

