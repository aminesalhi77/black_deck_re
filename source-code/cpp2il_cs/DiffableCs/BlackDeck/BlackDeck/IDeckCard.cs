namespace BlackDeck;

[NullableContext(1)]
public interface IDeckCard : ICardBase
{

	public IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 0
	}

	public float AbilityPowerPoints
	{
		 get { } //Length: 0
	}

	public float AntiCriticalChance
	{
		 get { } //Length: 0
	}

	public float AntiCriticalDamage
	{
		 get { } //Length: 0
	}

	public IDataModelArenaPlayer ArenaPlayer
	{
		 get { } //Length: 0
	}

	public BigNumber ArenaStrength
	{
		 get { } //Length: 0
	}

	public float ArtifactsCriticalChance
	{
		 get { } //Length: 0
	}

	public float ArtifactsCriticalDamage
	{
		 get { } //Length: 0
	}

	public float ArtifactSetBonus
	{
		 get { } //Length: 0
	}

	public BigNumber ArtifactsStrength
	{
		 get { } //Length: 0
	}

	public int Ascension
	{
		 get { } //Length: 0
	}

	public IConfigAscension AscensionModifiers
	{
		 get { } //Length: 0
	}

	public AttackPattern AttackPattern
	{
		 get { } //Length: 0
	}

	public int AttackTargetCount
	{
		 get { } //Length: 0
	}

	public AttackTypes AttackType
	{
		 get { } //Length: 0
	}

	public string AttackTypeName
	{
		 get { } //Length: 0
	}

	public float BaseAntiCriticalChance
	{
		 get { } //Length: 0
	}

	public float BaseAntiCriticalDamage
	{
		 get { } //Length: 0
	}

	public float BaseCriticalChance
	{
		 get { } //Length: 0
	}

	public float BaseCriticalDamage
	{
		 get { } //Length: 0
	}

	public BigNumber BaseStrength
	{
		 get { } //Length: 0
	}

	public string CardId
	{
		 get { } //Length: 0
	}

	public float CardSkinsAntiCriticalChance
	{
		 get { } //Length: 0
	}

	public float CardSkinsAntiCriticalDamage
	{
		 get { } //Length: 0
	}

	public float CardSkinsCriticalChance
	{
		 get { } //Length: 0
	}

	public float CardSkinsCriticalDamage
	{
		 get { } //Length: 0
	}

	public BigNumber CardSkinsStrength
	{
		 get { } //Length: 0
	}

	public CardTypes CardType
	{
		 get { } //Length: 0
	}

	public CardClassType ClassType
	{
		 get { } //Length: 0
	}

	public IConfigCard ConfigCard
	{
		 get { } //Length: 0
	}

	public float CriticalChance
	{
		 get { } //Length: 0
	}

	public float CriticalDamage
	{
		 get { } //Length: 0
	}

	public IDataModelCard DataDeckCard
	{
		 get { } //Length: 0
	}

	public string EffectName
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Effects
	{
		 get { } //Length: 0
	}

	public int Exp
	{
		 get { } //Length: 0
	}

	public int FoilLevel
	{
		 get { } //Length: 0
	}

	public string FQTN
	{
		 get { } //Length: 0
	}

	public FractionType FractionType
	{
		 get { } //Length: 0
	}

	public double GlobalStrengthMultiply
	{
		 get { } //Length: 0
	}

	public bool InCage
	{
		 get { } //Length: 0
	}

	public bool IsAbilitiesWithoutAscensionCheck
	{
		 get { } //Length: 0
	}

	public bool IsDead
	{
		 get { } //Length: 0
	}

	public bool IsFoil
	{
		 get { } //Length: 0
	}

	public bool IsGods
	{
		 get { } //Length: 0
	}

	public bool IsGuildBoss
	{
		 get { } //Length: 0
	}

	public bool IsLeader
	{
		 get { } //Length: 0
	}

	public bool IsMaxAscension
	{
		 get { } //Length: 0
	}

	public bool IsMaxFoil
	{
		 get { } //Length: 0
	}

	public bool IsMaxLevel
	{
		 get { } //Length: 0
	}

	public bool IsMaxRank
	{
		 get { } //Length: 0
	}

	public bool IsMaxTraitLevel
	{
		 get { } //Length: 0
	}

	public bool IsNotCollected
	{
		 get { } //Length: 0
	}

	public bool IsOld
	{
		 get { } //Length: 0
	}

	public bool IsSupportFoil
	{
		 get { } //Length: 0
	}

	public bool IsTrait
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public int MaxLevel
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public double NonEquipPower
	{
		 get { } //Length: 0
	}

	public BigNumber Power
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public int RankBase
	{
		 get { } //Length: 0
	}

	public RarityType RarityType
	{
		 get { } //Length: 0
	}

	public float SkillsCriticalChance
	{
		 get { } //Length: 0
	}

	public float SkillsCriticalDamage
	{
		 get { } //Length: 0
	}

	public IStageCardsConfig StageCardConfig
	{
		 get { } //Length: 0
	}

	public BigNumber Strength
	{
		 get { } //Length: 0
	}

	public BattleTeamType TeamType
	{
		 get { } //Length: 0
	}

	public BigNumber TownHallStrength
	{
		 get { } //Length: 0
	}

	public int TraitLevel
	{
		 get { } //Length: 0
	}

	public float TraitsAntiCriticalChance
	{
		 get { } //Length: 0
	}

	public float TraitsAntiCriticalDamage
	{
		 get { } //Length: 0
	}

	public BigNumber TraitsStrength
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public ITribe Tribe
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	public float get_AbilityPowerPoints() { }

	public float get_AntiCriticalChance() { }

	public float get_AntiCriticalDamage() { }

	public IDataModelArenaPlayer get_ArenaPlayer() { }

	public BigNumber get_ArenaStrength() { }

	public float get_ArtifactsCriticalChance() { }

	public float get_ArtifactsCriticalDamage() { }

	public float get_ArtifactSetBonus() { }

	public BigNumber get_ArtifactsStrength() { }

	public int get_Ascension() { }

	public IConfigAscension get_AscensionModifiers() { }

	public AttackPattern get_AttackPattern() { }

	public int get_AttackTargetCount() { }

	public AttackTypes get_AttackType() { }

	public string get_AttackTypeName() { }

	public float get_BaseAntiCriticalChance() { }

	public float get_BaseAntiCriticalDamage() { }

	public float get_BaseCriticalChance() { }

	public float get_BaseCriticalDamage() { }

	public BigNumber get_BaseStrength() { }

	public string get_CardId() { }

	public float get_CardSkinsAntiCriticalChance() { }

	public float get_CardSkinsAntiCriticalDamage() { }

	public float get_CardSkinsCriticalChance() { }

	public float get_CardSkinsCriticalDamage() { }

	public BigNumber get_CardSkinsStrength() { }

	public CardTypes get_CardType() { }

	public CardClassType get_ClassType() { }

	public IConfigCard get_ConfigCard() { }

	public float get_CriticalChance() { }

	public float get_CriticalDamage() { }

	public IDataModelCard get_DataDeckCard() { }

	public string get_EffectName() { }

	public IReadOnlyList<String> get_Effects() { }

	public int get_Exp() { }

	public int get_FoilLevel() { }

	public string get_FQTN() { }

	public FractionType get_FractionType() { }

	public double get_GlobalStrengthMultiply() { }

	public bool get_InCage() { }

	public bool get_IsAbilitiesWithoutAscensionCheck() { }

	public bool get_IsDead() { }

	public bool get_IsFoil() { }

	public bool get_IsGods() { }

	public bool get_IsGuildBoss() { }

	public bool get_IsLeader() { }

	public bool get_IsMaxAscension() { }

	public bool get_IsMaxFoil() { }

	public bool get_IsMaxLevel() { }

	public bool get_IsMaxRank() { }

	public bool get_IsMaxTraitLevel() { }

	public bool get_IsNotCollected() { }

	public bool get_IsOld() { }

	public bool get_IsSupportFoil() { }

	public bool get_IsTrait() { }

	public int get_Level() { }

	public int get_MaxLevel() { }

	public string get_Name() { }

	public double get_NonEquipPower() { }

	public BigNumber get_Power() { }

	public int get_Rank() { }

	public int get_RankBase() { }

	public RarityType get_RarityType() { }

	public float get_SkillsCriticalChance() { }

	public float get_SkillsCriticalDamage() { }

	public IStageCardsConfig get_StageCardConfig() { }

	public BigNumber get_Strength() { }

	public BattleTeamType get_TeamType() { }

	public BigNumber get_TownHallStrength() { }

	public int get_TraitLevel() { }

	public float get_TraitsAntiCriticalChance() { }

	public float get_TraitsAntiCriticalDamage() { }

	public BigNumber get_TraitsStrength() { }

	[NullableContext(2)]
	public ITribe get_Tribe() { }

	public IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(AbilitySlot slot) { }

	public int GetAbilityLevelBySlot(AbilitySlot slot) { }

	public IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(AbilitySlot abilitySlot) { }

	public IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins() { }

	public int GetAttachedCardSkinsCount() { }

	[NullableContext(2)]
	public string GetSelectedSkinId() { }

	public bool HasTag(string tag) { }

	public void SetAbilitiesWithoutAscensionCheck() { }

	public void UpdateStats() { }

}

