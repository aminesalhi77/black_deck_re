namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilityBase
{

	public AbilityRarityType AbilityRarityType
	{
		 get { } //Length: 0
	}

	public AbilityType AbilityType
	{
		 get { } //Length: 0
	}

	public string AfflictedIcon
	{
		 get { } //Length: 0
	}

	public float Balance
	{
		 get { } //Length: 0
	}

	public bool CalculateTurnsBeforeGiftCards
	{
		 get { } //Length: 0
	}

	public float ChanceOfTrigger
	{
		 get { } //Length: 0
	}

	public string ChangedProperty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool CheckChanceOnTrigger
	{
		 get { } //Length: 0
	}

	public float CustomValue
	{
		 get { } //Length: 0
	}

	public int Duration
	{
		 get { } //Length: 0
	}

	public AbilityDurationType DurationType
	{
		 get { } //Length: 0
	}

	public string EffectLocalizationKey
	{
		 get { } //Length: 0
	}

	public AbilityEffectQualityType EffectQuality
	{
		 get { } //Length: 0
	}

	public bool ExtraSuppressCheck
	{
		 get { } //Length: 0
	}

	public int ID
	{
		 get { } //Length: 0
	}

	public bool IncreaseLimitWithoutTarget
	{
		 get { } //Length: 0
	}

	public int Limit
	{
		 get { } //Length: 0
	}

	public int LimitPerTurn
	{
		 get { } //Length: 0
	}

	public int LimitTriggersPerTurn
	{
		 get { } //Length: 0
	}

	public string LocalizationKey
	{
		 get { } //Length: 0
	}

	public bool MirrorToOpposingSide
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public string NameLocKey
	{
		 get { } //Length: 0
	}

	public float PowerPoints
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys
	{
		 get { } //Length: 0
	}

	public bool RemoveOnDeath
	{
		 get { } //Length: 0
	}

	public string SelfIcon
	{
		 get { } //Length: 0
	}

	public string ShortLocalizationKey
	{
		 get { } //Length: 0
	}

	public bool StaticValue
	{
		 get { } //Length: 0
	}

	public string StatusIcon
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> Tags
	{
		 get { } //Length: 0
	}

	public int TargetCount
	{
		 get { } //Length: 0
	}

	public AbilityTargetFilterType TargetFilterType
	{
		 get { } //Length: 0
	}

	public int TargetLimit
	{
		 get { } //Length: 0
	}

	public AbilityTargetPriorityMode TargetPriorityMode
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IAbilitiesTargetTags> TargetTags
	{
		 get { } //Length: 0
	}

	public AbilityTargetType TargetType
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<AbilityTriggerType> TriggerType
	{
		 get { } //Length: 0
	}

	public int Turns
	{
		 get { } //Length: 0
	}

	public bool UseAccuracy
	{
		 get { } //Length: 0
	}

	public bool UseStrength
	{
		 get { } //Length: 0
	}

	public float Value
	{
		 get { } //Length: 0
	}

	public AbilityValueType ValueType
	{
		 get { } //Length: 0
	}

	public AbilityRarityType get_AbilityRarityType() { }

	public AbilityType get_AbilityType() { }

	public string get_AfflictedIcon() { }

	public float get_Balance() { }

	public bool get_CalculateTurnsBeforeGiftCards() { }

	public float get_ChanceOfTrigger() { }

	public string get_ChangedProperty() { }

	public bool get_CheckChanceOnTrigger() { }

	public float get_CustomValue() { }

	public int get_Duration() { }

	public AbilityDurationType get_DurationType() { }

	public string get_EffectLocalizationKey() { }

	public AbilityEffectQualityType get_EffectQuality() { }

	public bool get_ExtraSuppressCheck() { }

	public int get_ID() { }

	public bool get_IncreaseLimitWithoutTarget() { }

	public int get_Limit() { }

	public int get_LimitPerTurn() { }

	public int get_LimitTriggersPerTurn() { }

	public string get_LocalizationKey() { }

	public bool get_MirrorToOpposingSide() { }

	public string get_Name() { }

	public string get_NameLocKey() { }

	public float get_PowerPoints() { }

	public IReadOnlyList<IPropertyLocalizationKey> get_PropertyLocalizationKeys() { }

	public bool get_RemoveOnDeath() { }

	public string get_SelfIcon() { }

	public string get_ShortLocalizationKey() { }

	public bool get_StaticValue() { }

	public string get_StatusIcon() { }

	public IReadOnlyList<String> get_Tags() { }

	public int get_TargetCount() { }

	public AbilityTargetFilterType get_TargetFilterType() { }

	public int get_TargetLimit() { }

	public AbilityTargetPriorityMode get_TargetPriorityMode() { }

	public IReadOnlyList<IAbilitiesTargetTags> get_TargetTags() { }

	public AbilityTargetType get_TargetType() { }

	public IReadOnlyList<AbilityTriggerType> get_TriggerType() { }

	public int get_Turns() { }

	public bool get_UseAccuracy() { }

	public bool get_UseStrength() { }

	public float get_Value() { }

	public AbilityValueType get_ValueType() { }

	public BigNumber GetEffectValue(BigNumber strength) { }

	public string GetPropertyLocKey(string key) { }

	public float GetValueForCardPropertyType(CardPropertyType type) { }

	public void set_ChangedProperty(string value) { }

}

