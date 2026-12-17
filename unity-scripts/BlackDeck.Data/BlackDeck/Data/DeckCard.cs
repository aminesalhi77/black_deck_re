using System.Collections.Generic;
using Cysharp.Text;

namespace BlackDeck.Data;

internal class DeckCard : IDeckCard, ICardBase
{
	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatName;

	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatDescription;

	private static readonly Utf8PreparedFormat<ConfigEnums.CardTypes, string> FormatStory;

	private readonly IConfig _config;

	private readonly IDataModelCard _dataDeckCard;

	private readonly DataFeatureCardInfo _featureCardInfo;

	private readonly DataFeatureCardLevelCap _featureCardLevelCap;

	private readonly DataFeatureCardTraits _featureCardTraits;

	private readonly DataFeatureCardSkins _featureCardSkins;

	private readonly DataFeatureRank _dataFeatureRank;

	private readonly DataFeatureCardsStats _dataFeatureCardsStats;

	private readonly Dictionary<ConfigEnums.AbilitySlot, List<IConfigAbilityBase>> _abilitiesBySlots;

	private readonly int _traitLevel;

	private readonly string? _skinId;

	public IDataModelCard DataDeckCard => null;

	public IConfigCard ConfigCard => null;

	public string Name => null;

	public string CardId => null;

	public int Level => 0;

	public int Exp => 0;

	public int Rank => 0;

	public int Ascension => 0;

	public bool IsOld => false;

	public bool IsFoil => false;

	public int FoilLevel => 0;

	public bool IsTrait => false;

	public int TraitLevel => 0;

	public bool IsMaxTraitLevel => false;

	public string FQTN => null;

	public bool IsLeader => false;

	public bool IsGuildBoss => false;

	public bool InCage { get; }

	public bool IsSupportFoil { get; }

	public bool IsDead { get; }

	public bool IsNotCollected { get; }

	public IStageCardsConfig StageCardConfig { get; }

	public ConfigEnums.BattleTeamType TeamType { get; }

	public IDataModelArenaPlayer ArenaPlayer { get; }

	public BigNumber Strength { get; private set; }

	public float CriticalChance { get; private set; }

	public float CriticalDamage { get; private set; }

	public float AntiCriticalChance { get; private set; }

	public float AntiCriticalDamage { get; private set; }

	public BigNumber Power { get; private set; }

	public BigNumber BaseStrength { get; private set; }

	public float BaseCriticalChance { get; private set; }

	public float BaseCriticalDamage { get; private set; }

	public float BaseAntiCriticalChance { get; private set; }

	public float BaseAntiCriticalDamage { get; private set; }

	public float TraitsAntiCriticalChance { get; private set; }

	public float TraitsAntiCriticalDamage { get; private set; }

	public BigNumber TraitsStrength { get; private set; }

	public BigNumber CardSkinsStrength { get; private set; }

	public float CardSkinsCriticalChance { get; private set; }

	public float CardSkinsCriticalDamage { get; private set; }

	public float CardSkinsAntiCriticalChance { get; private set; }

	public float CardSkinsAntiCriticalDamage { get; private set; }

	public float SkillsCriticalChance { get; private set; }

	public float SkillsCriticalDamage { get; private set; }

	public BigNumber ArtifactsStrength { get; private set; }

	public float ArtifactsCriticalChance { get; private set; }

	public float ArtifactsCriticalDamage { get; private set; }

	public double GlobalStrengthMultiply => 0.0;

	public BigNumber TownHallStrength { get; private set; }

	public BigNumber ArenaStrength { get; private set; }

	public double NonEquipPower { get; private set; }

	public ConfigEnums.RarityType RarityType => ConfigEnums.RarityType.None;

	public ConfigEnums.CardClassType ClassType => ConfigEnums.CardClassType.None;

	public ConfigEnums.CardTypes CardType => ConfigEnums.CardTypes.Unit;

	public int RankBase => 0;

	public string SpriteName => null;

	public bool IsAbilitiesWithoutAscensionCheck { get; private set; }

	public ITribe? Tribe { get; private set; }

	public string AttackTypeName => null;

	public ConfigEnums.AttackTypes AttackType => ConfigEnums.AttackTypes.Melee;

	public ConfigEnums.AttackPattern AttackPattern => ConfigEnums.AttackPattern.Default;

	public int AttackTargetCount => 0;

	public ConfigEnums.FractionType FractionType => ConfigEnums.FractionType.None;

	public IReadOnlyList<IConfigAbilityBase> Abilities { get; private set; }

	public IConfigAscension AscensionModifiers { get; private set; }

	public int MaxLevel => 0;

	public bool IsMaxLevel => false;

	public bool IsMaxRank => false;

	public bool IsMaxAscension => false;

	public bool IsMaxFoil => false;

	public IReadOnlyList<string> Effects { get; private set; }

	public string EffectName { get; private set; }

	public float AbilityPowerPoints { get; private set; }

	public float ArtifactSetBonus { get; private set; }

	public bool IsGods => false;

	public DeckCard(IDataContext context, IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string? skinId = null)
	{
	}

	public IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot)
	{
		return null;
	}

	public IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(ConfigEnums.AbilitySlot abilitySlot)
	{
		return null;
	}

	public int GetAbilityLevelBySlot(ConfigEnums.AbilitySlot slot)
	{
		return 0;
	}

	public void SetAbilitiesWithoutAscensionCheck()
	{
	}

	public string? GetSelectedSkinId()
	{
		return null;
	}

	public int GetAttachedCardSkinsCount()
	{
		return 0;
	}

	public IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins()
	{
		return null;
	}

	private string? GetModifiedSkinId(string? selectedSkinId)
	{
		return null;
	}

	private void CheckAbilities(ConfigEnums.AbilitySlot slot, List<IConfigAbilityBase> passedAbilities)
	{
	}

	public void UpdateStats()
	{
	}

	public bool HasTag(string tag)
	{
		return false;
	}

	private IReadOnlyList<IConfigAbilityBase> GetAbilities()
	{
		return null;
	}

	private IConfigAscension GetAscensionModifiers()
	{
		return null;
	}

	private List<string> GetEffects()
	{
		return null;
	}

	private string GetEffectName()
	{
		return null;
	}

	private float GetAbilityPowerPoints()
	{
		return 0f;
	}

	private float GetArtifactSetBonus()
	{
		return 0f;
	}

	private double GetArenaStrength()
	{
		return 0.0;
	}

	private double GetTownHallStrength()
	{
		return 0.0;
	}

	private double GetTownHallFactionsStrength()
	{
		return 0.0;
	}

	private double GetTownHallCardClassesStrength()
	{
		return 0.0;
	}

	private IConfigTraitLevel? GetTraitsBonusConfig()
	{
		return null;
	}

	private void SetupCardSkinsStatsBonus()
	{
	}

	private void ResetCardSkinsStats()
	{
	}

	private void ApplyCardSkinsStats()
	{
	}
}
