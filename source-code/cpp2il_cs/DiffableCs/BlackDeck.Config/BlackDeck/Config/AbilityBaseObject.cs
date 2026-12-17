namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public abstract class AbilityBaseObject : BaseConfig, IConfigAbilityBase
{
	[Header("Main")]
	[SerializeField]
	protected List<String> tags; //Field offset: 0x18
	[SerializeField]
	[Space]
	[SpriteName(IconsType::Ability (0))]
	protected string selfIconString; //Field offset: 0x20
	[SerializeField]
	[SpriteName(IconsType::Ability (0))]
	protected string afflictedIconString; //Field offset: 0x28
	[SerializeField]
	[SpriteName(IconsType::Ability (0))]
	protected string statusIconString; //Field offset: 0x30
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	protected AbilityIconType selfIcon; //Field offset: 0x38
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	protected AbilityIconType afflictedIcon; //Field offset: 0x3C
	[HideInInspector]
	[Obsolete]
	[SerializeField]
	protected AbilityIconType statusIcon; //Field offset: 0x40
	[SerializeField]
	protected AbilityRarityType abilityRarityType; //Field offset: 0x44
	[SerializeField]
	[Space]
	protected string localizationKey; //Field offset: 0x48
	[SerializeField]
	[Space]
	protected List<PropertyLocalizationKey> propertyLocalizationKeys; //Field offset: 0x50
	[SerializeField]
	[Space]
	protected string shortLocalizationKey; //Field offset: 0x58
	[SerializeField]
	protected string effectLocalizationKey; //Field offset: 0x60
	[SerializeField]
	protected float localizationCustomValue; //Field offset: 0x68
	[SerializeField]
	[Space]
	protected AbilityEffectQualityType effectQuality; //Field offset: 0x6C
	[SerializeField]
	[Space]
	protected float powerPoints; //Field offset: 0x70
	[SerializeField]
	[Space]
	protected float balance; //Field offset: 0x74
	[SerializeField]
	protected bool useStrength; //Field offset: 0x78
	[SerializeField]
	[Space]
	protected List<AbilityTriggerType> triggerType; //Field offset: 0x80
	[SerializeField]
	[Space]
	protected int targetCount; //Field offset: 0x88
	[SerializeField]
	protected AbilityTargetType targetType; //Field offset: 0x8C
	[SerializeField]
	protected AbilityTargetFilterType targetFilterType; //Field offset: 0x90
	[SerializeField]
	protected AbilityTargetPriorityMode targetPriorityMode; //Field offset: 0x94
	[SerializeField]
	[Space]
	protected List<AbilitiesTargetTags> targetTags; //Field offset: 0x98
	[SerializeField]
	[Space]
	[Tooltip("Use only with BeforeGiftCards Trigger and only one Trigger at List")]
	protected bool calculateTurnsBeforeGiftCards; //Field offset: 0xA0
	[SerializeField]
	protected int turns; //Field offset: 0xA4
	[SerializeField]
	[Space]
	protected int limit; //Field offset: 0xA8
	[SerializeField]
	protected int limitTriggersPerTurn; //Field offset: 0xAC
	[SerializeField]
	protected int limitPerTurn; //Field offset: 0xB0
	[SerializeField]
	protected int targetLimit; //Field offset: 0xB4
	[SerializeField]
	[Space]
	protected int duration; //Field offset: 0xB8
	[SerializeField]
	protected bool removeOnDeath; //Field offset: 0xBC
	[SerializeField]
	[Space]
	protected float chanceOfTrigger; //Field offset: 0xC0
	[SerializeField]
	protected bool useAccuracy; //Field offset: 0xC4
	[SerializeField]
	protected bool checkChanceOnTrigger; //Field offset: 0xC5
	[SerializeField]
	[Space]
	protected AbilityDurationType durationType; //Field offset: 0xC8
	[SerializeField]
	[Space]
	protected float value; //Field offset: 0xCC
	[SerializeField]
	protected bool staticValue; //Field offset: 0xD0
	[SerializeField]
	protected AbilityValueType valueType; //Field offset: 0xD4
	[SerializeField]
	[Space]
	protected bool extraSuppressCheck; //Field offset: 0xD8
	[SerializeField]
	protected bool mirrorToOpposingSide; //Field offset: 0xD9
	[SerializeField]
	protected bool increaseLimitWithoutTarget; //Field offset: 0xDA
	[CompilerGenerated]
	private string <ChangedProperty>k__BackingField; //Field offset: 0xE0

	public override AbilityRarityType AbilityRarityType
	{
		 get { } //Length: 8
	}

	public abstract AbilityType AbilityType
	{
		 get { } //Length: 0
	}

	public override string AfflictedIcon
	{
		 get { } //Length: 12
	}

	public override float Balance
	{
		 get { } //Length: 8
	}

	public override bool CalculateTurnsBeforeGiftCards
	{
		 get { } //Length: 8
	}

	public override float ChanceOfTrigger
	{
		 get { } //Length: 8
	}

	public override string ChangedProperty
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool CheckChanceOnTrigger
	{
		 get { } //Length: 8
	}

	public override float CustomValue
	{
		 get { } //Length: 8
	}

	public override int Duration
	{
		 get { } //Length: 8
	}

	public override AbilityDurationType DurationType
	{
		 get { } //Length: 8
	}

	public override string EffectLocalizationKey
	{
		 get { } //Length: 8
	}

	public override AbilityEffectQualityType EffectQuality
	{
		 get { } //Length: 8
	}

	public override bool ExtraSuppressCheck
	{
		 get { } //Length: 8
	}

	public override int ID
	{
		 get { } //Length: 8
	}

	public override bool IncreaseLimitWithoutTarget
	{
		 get { } //Length: 8
	}

	public override int Limit
	{
		 get { } //Length: 8
	}

	public override int LimitPerTurn
	{
		 get { } //Length: 8
	}

	public override int LimitTriggersPerTurn
	{
		 get { } //Length: 8
	}

	public override string LocalizationKey
	{
		 get { } //Length: 8
	}

	public override bool MirrorToOpposingSide
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public override string NameLocKey
	{
		 get { } //Length: 108
	}

	public override float PowerPoints
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys
	{
		 get { } //Length: 8
	}

	public override bool RemoveOnDeath
	{
		 get { } //Length: 8
	}

	public override string SelfIcon
	{
		 get { } //Length: 12
	}

	public override string ShortLocalizationKey
	{
		 get { } //Length: 8
	}

	public override bool StaticValue
	{
		 get { } //Length: 8
	}

	public override string StatusIcon
	{
		 get { } //Length: 12
	}

	public override IReadOnlyList<String> Tags
	{
		 get { } //Length: 8
	}

	public override int TargetCount
	{
		 get { } //Length: 8
	}

	public override AbilityTargetFilterType TargetFilterType
	{
		 get { } //Length: 8
	}

	public override int TargetLimit
	{
		 get { } //Length: 8
	}

	public override AbilityTargetPriorityMode TargetPriorityMode
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesTargetTags> TargetTags
	{
		 get { } //Length: 8
	}

	public override AbilityTargetType TargetType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<AbilityTriggerType> TriggerType
	{
		 get { } //Length: 8
	}

	public override int Turns
	{
		 get { } //Length: 8
	}

	public override bool UseAccuracy
	{
		 get { } //Length: 8
	}

	public override bool UseStrength
	{
		 get { } //Length: 8
	}

	public override float Value
	{
		 get { } //Length: 8
	}

	public override AbilityValueType ValueType
	{
		 get { } //Length: 8
	}

	protected AbilityBaseObject() { }

	public override AbilityRarityType get_AbilityRarityType() { }

	public abstract AbilityType get_AbilityType() { }

	public override string get_AfflictedIcon() { }

	public override float get_Balance() { }

	public override bool get_CalculateTurnsBeforeGiftCards() { }

	public override float get_ChanceOfTrigger() { }

	[CompilerGenerated]
	public override string get_ChangedProperty() { }

	public override bool get_CheckChanceOnTrigger() { }

	public override float get_CustomValue() { }

	public override int get_Duration() { }

	public override AbilityDurationType get_DurationType() { }

	public override string get_EffectLocalizationKey() { }

	public override AbilityEffectQualityType get_EffectQuality() { }

	public override bool get_ExtraSuppressCheck() { }

	public override int get_ID() { }

	public override bool get_IncreaseLimitWithoutTarget() { }

	public override int get_Limit() { }

	public override int get_LimitPerTurn() { }

	public override int get_LimitTriggersPerTurn() { }

	public override string get_LocalizationKey() { }

	public override bool get_MirrorToOpposingSide() { }

	public override string get_Name() { }

	public override string get_NameLocKey() { }

	public override float get_PowerPoints() { }

	public override IReadOnlyList<IPropertyLocalizationKey> get_PropertyLocalizationKeys() { }

	public override bool get_RemoveOnDeath() { }

	public override string get_SelfIcon() { }

	public override string get_ShortLocalizationKey() { }

	public override bool get_StaticValue() { }

	public override string get_StatusIcon() { }

	public override IReadOnlyList<String> get_Tags() { }

	public override int get_TargetCount() { }

	public override AbilityTargetFilterType get_TargetFilterType() { }

	public override int get_TargetLimit() { }

	public override AbilityTargetPriorityMode get_TargetPriorityMode() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_TargetTags() { }

	public override AbilityTargetType get_TargetType() { }

	public override IReadOnlyList<AbilityTriggerType> get_TriggerType() { }

	public override int get_Turns() { }

	public override bool get_UseAccuracy() { }

	public override bool get_UseStrength() { }

	public override float get_Value() { }

	public override AbilityValueType get_ValueType() { }

	public override BigNumber GetEffectValue(BigNumber strength) { }

	private string GetIcon(string iconName, AbilityIconType iconType) { }

	public override string GetPropertyLocKey(string key) { }

	public override float GetValueForCardPropertyType(CardPropertyType type) { }

	protected override void OnValidate() { }

	[CompilerGenerated]
	public override void set_ChangedProperty(string value) { }

}

