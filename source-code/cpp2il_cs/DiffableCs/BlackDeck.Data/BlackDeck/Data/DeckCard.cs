namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class DeckCard : IDeckCard, ICardBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkPlayerDeckCardSkin, Boolean> <>9__216_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetSelectedSkinId>b__216_0(NetworkPlayerDeckCardSkin c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass257_0
	{
		[Nullable(0)]
		public string effect; //Field offset: 0x10
		[Nullable(0)]
		public Func<IConfigAbilityBase, Boolean> <>9__2; //Field offset: 0x18

		public <>c__DisplayClass257_0() { }

		[NullableContext(0)]
		internal bool <GetEffects>b__0(IConfigAbilityBase a) { }

		[NullableContext(0)]
		internal bool <GetEffects>b__1(IConfigSetEquipment s) { }

		[NullableContext(0)]
		internal bool <GetEffects>b__2(IConfigAbilityBase a) { }

	}

	private static readonly Utf8PreparedFormat<CardTypes, String> FormatName; //Field offset: 0x0
	private static readonly Utf8PreparedFormat<CardTypes, String> FormatDescription; //Field offset: 0x8
	private static readonly Utf8PreparedFormat<CardTypes, String> FormatStory; //Field offset: 0x10
	private readonly IConfig _config; //Field offset: 0x10
	private readonly IDataModelCard _dataDeckCard; //Field offset: 0x18
	private readonly DataFeatureCardInfo _featureCardInfo; //Field offset: 0x20
	private readonly DataFeatureCardLevelCap _featureCardLevelCap; //Field offset: 0x28
	private readonly DataFeatureCardTraits _featureCardTraits; //Field offset: 0x30
	private readonly DataFeatureCardSkins _featureCardSkins; //Field offset: 0x38
	private readonly DataFeatureRank _dataFeatureRank; //Field offset: 0x40
	private readonly DataFeatureCardsStats _dataFeatureCardsStats; //Field offset: 0x48
	private readonly Dictionary<AbilitySlot, List`1<IConfigAbilityBase>> _abilitiesBySlots; //Field offset: 0x50
	private readonly int _traitLevel; //Field offset: 0x58
	[Nullable(2)]
	private readonly string _skinId; //Field offset: 0x60
	[CompilerGenerated]
	private readonly bool <InCage>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly bool <IsSupportFoil>k__BackingField; //Field offset: 0x69
	[CompilerGenerated]
	private readonly bool <IsDead>k__BackingField; //Field offset: 0x6A
	[CompilerGenerated]
	private readonly bool <IsNotCollected>k__BackingField; //Field offset: 0x6B
	[CompilerGenerated]
	private readonly IStageCardsConfig <StageCardConfig>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly BattleTeamType <TeamType>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IDataModelArenaPlayer <ArenaPlayer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private BigNumber <Strength>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private float <CriticalChance>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private float <CriticalDamage>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private float <AntiCriticalChance>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private float <AntiCriticalDamage>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private BigNumber <Power>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private BigNumber <BaseStrength>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private float <BaseCriticalChance>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private float <BaseCriticalDamage>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private float <BaseAntiCriticalChance>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private float <BaseAntiCriticalDamage>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private float <TraitsAntiCriticalChance>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private float <TraitsAntiCriticalDamage>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private BigNumber <TraitsStrength>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private BigNumber <CardSkinsStrength>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private float <CardSkinsCriticalChance>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private float <CardSkinsCriticalDamage>k__BackingField; //Field offset: 0x104
	[CompilerGenerated]
	private float <CardSkinsAntiCriticalChance>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private float <CardSkinsAntiCriticalDamage>k__BackingField; //Field offset: 0x10C
	[CompilerGenerated]
	private float <SkillsCriticalChance>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private float <SkillsCriticalDamage>k__BackingField; //Field offset: 0x114
	[CompilerGenerated]
	private BigNumber <ArtifactsStrength>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private float <ArtifactsCriticalChance>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private float <ArtifactsCriticalDamage>k__BackingField; //Field offset: 0x12C
	[CompilerGenerated]
	private BigNumber <TownHallStrength>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private BigNumber <ArenaStrength>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private double <NonEquipPower>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private bool <IsAbilitiesWithoutAscensionCheck>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[Nullable(2)]
	private ITribe <Tribe>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private IReadOnlyList<IConfigAbilityBase> <Abilities>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private IConfigAscension <AscensionModifiers>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private IReadOnlyList<String> <Effects>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private string <EffectName>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private float <AbilityPowerPoints>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private float <ArtifactSetBonus>k__BackingField; //Field offset: 0x18C

	public private override IReadOnlyList<IConfigAbilityBase> Abilities
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private override float AbilityPowerPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float AntiCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float AntiCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IDataModelArenaPlayer ArenaPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override BigNumber ArenaStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public private override float ArtifactsCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float ArtifactsCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float ArtifactSetBonus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber ArtifactsStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public override int Ascension
	{
		 get { } //Length: 164
	}

	public private override IConfigAscension AscensionModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override AttackPattern AttackPattern
	{
		 get { } //Length: 172
	}

	public override int AttackTargetCount
	{
		 get { } //Length: 180
	}

	public override AttackTypes AttackType
	{
		 get { } //Length: 172
	}

	public override string AttackTypeName
	{
		 get { } //Length: 232
	}

	public private override float BaseAntiCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float BaseAntiCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float BaseCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float BaseCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber BaseStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override string CardId
	{
		 get { } //Length: 164
	}

	public private override float CardSkinsAntiCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float CardSkinsAntiCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float CardSkinsCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float CardSkinsCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber CardSkinsStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override CardTypes CardType
	{
		 get { } //Length: 172
	}

	public override CardClassType ClassType
	{
		 get { } //Length: 172
	}

	public override IConfigCard ConfigCard
	{
		 get { } //Length: 160
	}

	public private override float CriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float CriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IDataModelCard DataDeckCard
	{
		 get { } //Length: 8
	}

	public private override string EffectName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private override IReadOnlyList<String> Effects
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override int Exp
	{
		 get { } //Length: 164
	}

	public override int FoilLevel
	{
		 get { } //Length: 164
	}

	public override string FQTN
	{
		 get { } //Length: 164
	}

	public override FractionType FractionType
	{
		 get { } //Length: 172
	}

	public override double GlobalStrengthMultiply
	{
		 get { } //Length: 428
	}

	public override bool InCage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override bool IsAbilitiesWithoutAscensionCheck
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public override bool IsDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsFoil
	{
		 get { } //Length: 176
	}

	public override bool IsGods
	{
		 get { } //Length: 28
	}

	public override bool IsGuildBoss
	{
		 get { } //Length: 184
	}

	public override bool IsLeader
	{
		 get { } //Length: 196
	}

	public override bool IsMaxAscension
	{
		 get { } //Length: 188
	}

	public override bool IsMaxFoil
	{
		 get { } //Length: 300
	}

	public override bool IsMaxLevel
	{
		 get { } //Length: 188
	}

	public override bool IsMaxRank
	{
		 get { } //Length: 208
	}

	public override bool IsMaxTraitLevel
	{
		 get { } //Length: 324
	}

	public override bool IsNotCollected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsOld
	{
		 get { } //Length: 164
	}

	public override bool IsSupportFoil
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override bool IsTrait
	{
		 get { } //Length: 24
	}

	public override int Level
	{
		 get { } //Length: 164
	}

	public override int MaxLevel
	{
		 get { } //Length: 456
	}

	public override string Name
	{
		 get { } //Length: 164
	}

	public private override double NonEquipPower
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber Power
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override int Rank
	{
		 get { } //Length: 164
	}

	public override int RankBase
	{
		 get { } //Length: 4
	}

	public override RarityType RarityType
	{
		 get { } //Length: 172
	}

	public private override float SkillsCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float SkillsCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string SpriteName
	{
		 get { } //Length: 292
	}

	public override IStageCardsConfig StageCardConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override BigNumber Strength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public override BattleTeamType TeamType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override BigNumber TownHallStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public override int TraitLevel
	{
		 get { } //Length: 224
	}

	public private override float TraitsAntiCriticalChance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override float TraitsAntiCriticalDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override BigNumber TraitsStrength
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[Nullable(2)]
	public private override ITribe Tribe
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 16
	}

	private static DeckCard() { }

	public DeckCard(IDataContext context, IDataModelCard dataDeckCard, BattleTeamType team = 0, IDataModelArenaPlayer arenaPlayer = null, bool inCage = false, IStageCardsConfig stageCardConfig = null, bool isSupportFoil = true, bool isDead = false, bool isNotCollected = false, int traitLevel = 0, string skinId = null) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetArenaStrength>b__261_0(IConfigArenaLeague l) { }

	private void ApplyCardSkinsStats() { }

	private void CheckAbilities(AbilitySlot slot, List<IConfigAbilityBase> passedAbilities) { }

	[CompilerGenerated]
	public override IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	[CompilerGenerated]
	public override float get_AbilityPowerPoints() { }

	[CompilerGenerated]
	public override float get_AntiCriticalChance() { }

	[CompilerGenerated]
	public override float get_AntiCriticalDamage() { }

	[CompilerGenerated]
	public override IDataModelArenaPlayer get_ArenaPlayer() { }

	[CompilerGenerated]
	public override BigNumber get_ArenaStrength() { }

	[CompilerGenerated]
	public override float get_ArtifactsCriticalChance() { }

	[CompilerGenerated]
	public override float get_ArtifactsCriticalDamage() { }

	[CompilerGenerated]
	public override float get_ArtifactSetBonus() { }

	[CompilerGenerated]
	public override BigNumber get_ArtifactsStrength() { }

	public override int get_Ascension() { }

	[CompilerGenerated]
	public override IConfigAscension get_AscensionModifiers() { }

	public override AttackPattern get_AttackPattern() { }

	public override int get_AttackTargetCount() { }

	public override AttackTypes get_AttackType() { }

	public override string get_AttackTypeName() { }

	[CompilerGenerated]
	public override float get_BaseAntiCriticalChance() { }

	[CompilerGenerated]
	public override float get_BaseAntiCriticalDamage() { }

	[CompilerGenerated]
	public override float get_BaseCriticalChance() { }

	[CompilerGenerated]
	public override float get_BaseCriticalDamage() { }

	[CompilerGenerated]
	public override BigNumber get_BaseStrength() { }

	public override string get_CardId() { }

	[CompilerGenerated]
	public override float get_CardSkinsAntiCriticalChance() { }

	[CompilerGenerated]
	public override float get_CardSkinsAntiCriticalDamage() { }

	[CompilerGenerated]
	public override float get_CardSkinsCriticalChance() { }

	[CompilerGenerated]
	public override float get_CardSkinsCriticalDamage() { }

	[CompilerGenerated]
	public override BigNumber get_CardSkinsStrength() { }

	public override CardTypes get_CardType() { }

	public override CardClassType get_ClassType() { }

	public override IConfigCard get_ConfigCard() { }

	[CompilerGenerated]
	public override float get_CriticalChance() { }

	[CompilerGenerated]
	public override float get_CriticalDamage() { }

	public override IDataModelCard get_DataDeckCard() { }

	[CompilerGenerated]
	public override string get_EffectName() { }

	[CompilerGenerated]
	public override IReadOnlyList<String> get_Effects() { }

	public override int get_Exp() { }

	public override int get_FoilLevel() { }

	public override string get_FQTN() { }

	public override FractionType get_FractionType() { }

	public override double get_GlobalStrengthMultiply() { }

	[CompilerGenerated]
	public override bool get_InCage() { }

	[CompilerGenerated]
	public override bool get_IsAbilitiesWithoutAscensionCheck() { }

	[CompilerGenerated]
	public override bool get_IsDead() { }

	public override bool get_IsFoil() { }

	public override bool get_IsGods() { }

	public override bool get_IsGuildBoss() { }

	public override bool get_IsLeader() { }

	public override bool get_IsMaxAscension() { }

	public override bool get_IsMaxFoil() { }

	public override bool get_IsMaxLevel() { }

	public override bool get_IsMaxRank() { }

	public override bool get_IsMaxTraitLevel() { }

	[CompilerGenerated]
	public override bool get_IsNotCollected() { }

	public override bool get_IsOld() { }

	[CompilerGenerated]
	public override bool get_IsSupportFoil() { }

	public override bool get_IsTrait() { }

	public override int get_Level() { }

	public override int get_MaxLevel() { }

	public override string get_Name() { }

	[CompilerGenerated]
	public override double get_NonEquipPower() { }

	[CompilerGenerated]
	public override BigNumber get_Power() { }

	public override int get_Rank() { }

	public override int get_RankBase() { }

	public override RarityType get_RarityType() { }

	[CompilerGenerated]
	public override float get_SkillsCriticalChance() { }

	[CompilerGenerated]
	public override float get_SkillsCriticalDamage() { }

	public override string get_SpriteName() { }

	[CompilerGenerated]
	public override IStageCardsConfig get_StageCardConfig() { }

	[CompilerGenerated]
	public override BigNumber get_Strength() { }

	[CompilerGenerated]
	public override BattleTeamType get_TeamType() { }

	[CompilerGenerated]
	public override BigNumber get_TownHallStrength() { }

	public override int get_TraitLevel() { }

	[CompilerGenerated]
	public override float get_TraitsAntiCriticalChance() { }

	[CompilerGenerated]
	public override float get_TraitsAntiCriticalDamage() { }

	[CompilerGenerated]
	public override BigNumber get_TraitsStrength() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override ITribe get_Tribe() { }

	private IReadOnlyList<IConfigAbilityBase> GetAbilities() { }

	public override IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(AbilitySlot slot) { }

	public override int GetAbilityLevelBySlot(AbilitySlot slot) { }

	private float GetAbilityPowerPoints() { }

	public override IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(AbilitySlot abilitySlot) { }

	private double GetArenaStrength() { }

	private float GetArtifactSetBonus() { }

	private IConfigAscension GetAscensionModifiers() { }

	public override IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins() { }

	public override int GetAttachedCardSkinsCount() { }

	private string GetEffectName() { }

	private List<String> GetEffects() { }

	[NullableContext(2)]
	private string GetModifiedSkinId(string selectedSkinId) { }

	[NullableContext(2)]
	public override string GetSelectedSkinId() { }

	private double GetTownHallCardClassesStrength() { }

	private double GetTownHallFactionsStrength() { }

	private double GetTownHallStrength() { }

	[NullableContext(2)]
	private IConfigTraitLevel GetTraitsBonusConfig() { }

	public override bool HasTag(string tag) { }

	private void ResetCardSkinsStats() { }

	[CompilerGenerated]
	private void set_Abilities(IReadOnlyList<IConfigAbilityBase> value) { }

	[CompilerGenerated]
	private void set_AbilityPowerPoints(float value) { }

	[CompilerGenerated]
	private void set_AntiCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_AntiCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_ArenaStrength(BigNumber value) { }

	[CompilerGenerated]
	private void set_ArtifactsCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_ArtifactsCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_ArtifactSetBonus(float value) { }

	[CompilerGenerated]
	private void set_ArtifactsStrength(BigNumber value) { }

	[CompilerGenerated]
	private void set_AscensionModifiers(IConfigAscension value) { }

	[CompilerGenerated]
	private void set_BaseAntiCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_BaseAntiCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_BaseCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_BaseCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_BaseStrength(BigNumber value) { }

	[CompilerGenerated]
	private void set_CardSkinsAntiCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_CardSkinsAntiCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_CardSkinsCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_CardSkinsCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_CardSkinsStrength(BigNumber value) { }

	[CompilerGenerated]
	private void set_CriticalChance(float value) { }

	[CompilerGenerated]
	private void set_CriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_EffectName(string value) { }

	[CompilerGenerated]
	private void set_Effects(IReadOnlyList<String> value) { }

	[CompilerGenerated]
	private void set_IsAbilitiesWithoutAscensionCheck(bool value) { }

	[CompilerGenerated]
	private void set_NonEquipPower(double value) { }

	[CompilerGenerated]
	private void set_Power(BigNumber value) { }

	[CompilerGenerated]
	private void set_SkillsCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_SkillsCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_Strength(BigNumber value) { }

	[CompilerGenerated]
	private void set_TownHallStrength(BigNumber value) { }

	[CompilerGenerated]
	private void set_TraitsAntiCriticalChance(float value) { }

	[CompilerGenerated]
	private void set_TraitsAntiCriticalDamage(float value) { }

	[CompilerGenerated]
	private void set_TraitsStrength(BigNumber value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_Tribe(ITribe value) { }

	public override void SetAbilitiesWithoutAscensionCheck() { }

	private void SetupCardSkinsStatsBonus() { }

	public override void UpdateStats() { }

}

