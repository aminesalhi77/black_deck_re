using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MainConfig", menuName = "ScriptableObject/Configs/MainConfig", order = 0)]
internal class MainConfig : BaseConfig, IConfigMain
{
	[Header("Playfab")]
	[SerializeField]
	public int maxPackageSize;

	[SerializeField]
	public int maxPackageSizeNakama;

	[SerializeField]
	public int syncDelayPassive;

	[SerializeField]
	public int syncDelayActive;

	[SerializeField]
	public int deckSyncDelay;

	[SerializeField]
	public bool activeOnPay;

	[SerializeField]
	public bool activeOnLink;

	[SerializeField]
	public bool activeOnArena;

	[Header("Base")]
	[SerializeField]
	private List<string> units;

	[Header("Redirect")]
	[SerializeField]
	private List<DataRedirect> redirectsData;

	[SerializeField]
	[Header("Data")]
	private List<ConfigEnums.ResourceType> possibleLootArena;

	[SerializeField]
	private List<ConfigEnums.ResourceType> possibleLootDungeons;

	[SerializeField]
	private List<string> possibleLootDungeonsCustom;

	[SerializeField]
	private List<string> possibleLootTowerCustom;

	[Header("Parameters")]
	[SerializeField]
	private bool useLegacyGetProfileLogic;

	[SerializeField]
	[Space]
	private int changeNamePrice;

	[SerializeField]
	private int minNameCharacters;

	[SerializeField]
	private int maxNameCharacters;

	[Space]
	[SerializeField]
	private int startCoins;

	[SerializeField]
	private int skipCraftGems;

	[Space]
	[SerializeField]
	private float towerCloseDelay;

	[SerializeField]
	private float towerSkipDelay;

	[Space]
	[SerializeField]
	private float maxDynamicPowerShift;

	[SerializeField]
	[Space]
	private float strengthMultiplier;

	[SerializeField]
	private float strengthMultiplierEpic;

	[SerializeField]
	private float strengthMultiplierLegendary;

	[Space]
	[SerializeField]
	private bool staminaCanOverflow;

	[SerializeField]
	private int staminaRegenBaseValue;

	[Space]
	[SerializeField]
	private int staminaArenaRegenBaseValue;

	[SerializeField]
	private int commonChipRegenBaseValue;

	[SerializeField]
	private int towerStaminaRegenBaseValue;

	[SerializeField]
	private int arenaFreeRefreshBaseValue;

	[SerializeField]
	private int fortuneSpinRefreshBaseValue;

	[Space]
	[SerializeField]
	private int maxUnitsSlots;

	[SerializeField]
	private int maxHeroesSlots;

	[SerializeField]
	[Space]
	private int autoplayAvailableStartChapter;

	[Space]
	[SerializeField]
	private int regenerationSkipTicketsCount;

	[SerializeField]
	[Space]
	private float xpBoostProc;

	[SerializeField]
	private int maxStaminaArena;

	[SerializeField]
	private DataPrice towerPriceData;

	[Space]
	[SerializeField]
	private int activeDaysHistoryLength;

	[SerializeField]
	private int maxDungeonsAllEnergy;

	[SerializeField]
	private int maxDungeonsFactionEnergy;

	[Header("Modifiers")]
	[SerializeField]
	private float modifierA;

	[SerializeField]
	private float modifierB;

	[SerializeField]
	private float modifierC;

	[Space]
	[SerializeField]
	private float evolutionRatio;

	[SerializeField]
	[Header("Support mail")]
	private string supportMail;

	[SerializeField]
	private string subjectMail;

	[Header("Colors")]
	[SerializeField]
	private Color whiteColor;

	[SerializeField]
	private Color greenColor;

	[SerializeField]
	private Color redColor;

	[SerializeField]
	private Color blackColor;

	[SerializeField]
	private Color yellowColor;

	[SerializeField]
	private Color violetColor;

	[Space]
	[SerializeField]
	private Color missionOpenColor;

	[SerializeField]
	private Color missionCompleteColor;

	[SerializeField]
	private Color missionPreview;

	[SerializeField]
	[Space]
	private Color defaultAbilityColor;

	[SerializeField]
	private Color epicAbilityColor;

	[SerializeField]
	private Color legendaryAbilityColor;

	[SerializeField]
	private Color foilAbilityColor;

	[SerializeField]
	[Space]
	private List<Color> rarityColors;

	[Header("CardInfo Active Page")]
	[SerializeField]
	private ConfigEnums.CardInfoPage codexWindow;

	[SerializeField]
	private ConfigEnums.CardInfoPage summonWindow;

	[SerializeField]
	private ConfigEnums.CardInfoPage liveOpsRewardWindow;

	[SerializeField]
	private ConfigEnums.CardInfoPage offerWindow;

	[SerializeField]
	private ConfigEnums.CardInfoPage fragmentWindow;

	[SerializeField]
	private ConfigEnums.CardInfoPage possibleLoot;

	[SerializeField]
	private ConfigEnums.CardInfoPage receivedLoot;

	[SerializeField]
	private ConfigEnums.CardInfoPage summonResult;

	[SerializeField]
	private ConfigEnums.CardInfoPage guildWindow;

	[SerializeField]
	private List<GroupUpdateTime> groupUpdateTimes;

	private Dictionary<string, DateTime> _groupUpdateTimes;

	public int MaxPackageSize => 0;

	public int MaxPackageSizeNakama => 0;

	public int DeckSyncDelay => 0;

	public bool ActiveOnPay => false;

	public bool ActiveOnLink => false;

	public bool ActiveOnArena => false;

	public IReadOnlyList<string> Units => null;

	public IReadOnlyList<ConfigEnums.ResourceType> PossibleLootArena => null;

	public IReadOnlyList<ConfigEnums.ResourceType> PossibleLootDungeons => null;

	public IReadOnlyList<string> PossibleLootDungeonsCustom => null;

	public IReadOnlyList<string> PossibleLootTowerCustom => null;

	public bool UseLegacyGetProfileLogic => false;

	public int MaxStaminaArena => 0;

	public int RegenerationSkipTicketsCount => 0;

	public float XPBoostProc => 0f;

	public int ChangeNamePrice => 0;

	public int MinNameCharacters => 0;

	public int MaxNameCharacters => 0;

	public int StartCoins => 0;

	public int SkipCraftGems => 0;

	public float TowerCloseDelay => 0f;

	public float TowerSkipDelay => 0f;

	public float MaxDynamicPowerShift => 0f;

	public float StrengthMultiplier => 0f;

	public float StrengthMultiplierEpic => 0f;

	public float StrengthMultiplierLegendary => 0f;

	public bool StaminaCanOverflow => false;

	public int StaminaRegenBaseValue => 0;

	public int StaminaArenaRegenBaseValue => 0;

	public int FreeCommonChipRegenBaseValue => 0;

	public int TowerStaminaRegenBaseValue => 0;

	public int ArenaFreeRefreshBaseValue => 0;

	public int FortuneSpinRefreshBaseValue => 0;

	public int MaxUnitsSlots => 0;

	public int MaxHeroesSlots => 0;

	public int AutoplayAvailableStartChapter => 0;

	public IDataPrice TowerPriceData => null;

	public int ActiveDaysHistoryLength => 0;

	public int MaxDungeonsAllEnergy => 0;

	public int MaxDungeonsFactionEnergy => 0;

	public float ModifierA => 0f;

	public float ModifierB => 0f;

	public float ModifierC => 0f;

	public float EvolutionRatio => 0f;

	public string SupportMail => null;

	public string SubjectMail => null;

	public Color MissionOpenColor => default;

	public Color MissionCompleteColor => default;

	public Color MissionPreview => default;

	public IReadOnlyList<Color> RarityColors => null;

	public ConfigEnums.CardInfoPage CodexWindow => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage SummonWindow => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage LiveOpsRewardWindow => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage OfferWindow => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage FragmentWindow => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage PossibleLoot => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage ReceivedLoot => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage SummonResult => ConfigEnums.CardInfoPage.Start;

	public ConfigEnums.CardInfoPage GuildWindow => ConfigEnums.CardInfoPage.Start;

	public IDataRedirect RedirectData(ConfigEnums.RedirectZone zone)
	{
		return null;
	}

	public Color GetColor(ConfigEnums.ColorType colorType)
	{
		return default;
	}

	public Color GetSkillColor(ConfigEnums.AbilityRarityType abilityRarityType)
	{
		return default;
	}

	public DateTime GetGroupUpdateTime(string tag)
	{
		return default;
	}
}
