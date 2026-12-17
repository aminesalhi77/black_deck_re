using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

public abstract class AbilityBaseObject : BaseConfig, IConfigAbilityBase
{
	[SerializeField]
	[Header("Main")]
	protected List<string> tags;

	[Space]
	[SerializeField]
	[SpriteName(SpriteNameAttribute.IconsType.Ability)]
	protected string selfIconString;

	[SerializeField]
	[SpriteName(SpriteNameAttribute.IconsType.Ability)]
	protected string afflictedIconString;

	[SpriteName(SpriteNameAttribute.IconsType.Ability)]
	[SerializeField]
	protected string statusIconString;

	[Obsolete]
	[HideInInspector]
	[SerializeField]
	protected ConfigEnums.AbilityIconType selfIcon;

	[Obsolete]
	[SerializeField]
	[HideInInspector]
	protected ConfigEnums.AbilityIconType afflictedIcon;

	[Obsolete]
	[HideInInspector]
	[SerializeField]
	protected ConfigEnums.AbilityIconType statusIcon;

	[SerializeField]
	protected ConfigEnums.AbilityRarityType abilityRarityType;

	[SerializeField]
	[Space]
	protected string localizationKey;

	[Space]
	[SerializeField]
	protected List<PropertyLocalizationKey> propertyLocalizationKeys;

	[Space]
	[SerializeField]
	protected string shortLocalizationKey;

	[SerializeField]
	protected string effectLocalizationKey;

	[SerializeField]
	protected float localizationCustomValue;

	[SerializeField]
	[Space]
	protected ConfigEnums.AbilityEffectQualityType effectQuality;

	[Space]
	[SerializeField]
	protected float powerPoints;

	[SerializeField]
	[Space]
	protected float balance;

	[SerializeField]
	protected bool useStrength;

	[Space]
	[SerializeField]
	protected List<ConfigEnums.AbilityTriggerType> triggerType;

	[Space]
	[SerializeField]
	protected int targetCount;

	[SerializeField]
	protected ConfigEnums.AbilityTargetType targetType;

	[SerializeField]
	protected ConfigEnums.AbilityTargetFilterType targetFilterType;

	[SerializeField]
	protected ConfigEnums.AbilityTargetPriorityMode targetPriorityMode;

	[SerializeField]
	[Space]
	protected List<AbilitiesTargetTags> targetTags;

	[Tooltip("Use only with BeforeGiftCards Trigger and only one Trigger at List")]
	[SerializeField]
	[Space]
	protected bool calculateTurnsBeforeGiftCards;

	[SerializeField]
	protected int turns;

	[SerializeField]
	[Space]
	protected int limit;

	[SerializeField]
	protected int limitTriggersPerTurn;

	[SerializeField]
	protected int limitPerTurn;

	[SerializeField]
	protected int targetLimit;

	[SerializeField]
	[Space]
	protected int duration;

	[SerializeField]
	protected bool removeOnDeath;

	[Space]
	[SerializeField]
	protected float chanceOfTrigger;

	[SerializeField]
	protected bool useAccuracy;

	[SerializeField]
	protected bool checkChanceOnTrigger;

	[SerializeField]
	[Space]
	protected ConfigEnums.AbilityDurationType durationType;

	[Space]
	[SerializeField]
	protected float value;

	[SerializeField]
	protected bool staticValue;

	[SerializeField]
	protected ConfigEnums.AbilityValueType valueType;

	[SerializeField]
	[Space]
	protected bool extraSuppressCheck;

	[SerializeField]
	protected bool mirrorToOpposingSide;

	[SerializeField]
	protected bool increaseLimitWithoutTarget;

	public IReadOnlyList<string> Tags => null;

	public string SelfIcon => null;

	public string AfflictedIcon => null;

	public string StatusIcon => null;

	public ConfigEnums.AbilityRarityType AbilityRarityType => ConfigEnums.AbilityRarityType.Default;

	public string LocalizationKey => null;

	public IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys => null;

	public string ShortLocalizationKey => null;

	public string EffectLocalizationKey => null;

	public float CustomValue => 0f;

	public ConfigEnums.AbilityEffectQualityType EffectQuality => ConfigEnums.AbilityEffectQualityType.None;

	public float PowerPoints => 0f;

	public float Balance => 0f;

	public bool UseStrength => false;

	public IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType => null;

	public int TargetCount => 0;

	public ConfigEnums.AbilityTargetType TargetType => ConfigEnums.AbilityTargetType.None;

	public ConfigEnums.AbilityTargetFilterType TargetFilterType => ConfigEnums.AbilityTargetFilterType.None;

	public ConfigEnums.AbilityTargetPriorityMode TargetPriorityMode => ConfigEnums.AbilityTargetPriorityMode.Random;

	public IReadOnlyList<IAbilitiesTargetTags> TargetTags => null;

	public bool CalculateTurnsBeforeGiftCards => false;

	public int Turns => 0;

	public int Limit => 0;

	public int LimitTriggersPerTurn => 0;

	public int LimitPerTurn => 0;

	public int TargetLimit => 0;

	public int Duration => 0;

	public bool RemoveOnDeath => false;

	public float ChanceOfTrigger => 0f;

	public bool UseAccuracy => false;

	public bool CheckChanceOnTrigger => false;

	public ConfigEnums.AbilityDurationType DurationType => ConfigEnums.AbilityDurationType.Turn;

	public float Value => 0f;

	public bool StaticValue => false;

	public ConfigEnums.AbilityValueType ValueType => ConfigEnums.AbilityValueType.None;

	public bool ExtraSuppressCheck => false;

	public bool MirrorToOpposingSide => false;

	public bool IncreaseLimitWithoutTarget => false;

	public string NameLocKey => null;

	public string ChangedProperty { get; set; }

	public string Name => null;

	public int ID => 0;

	public abstract ConfigEnums.AbilityType AbilityType { get; }

	public string GetPropertyLocKey(string key)
	{
		return null;
	}

	public BigNumber GetEffectValue(BigNumber strength)
	{
		return default;
	}

	private string GetIcon(string iconName, ConfigEnums.AbilityIconType iconType)
	{
		return null;
	}

	protected virtual void OnValidate()
	{
	}

	public float GetValueForCardPropertyType(CardPropertyType type)
	{
		return 0f;
	}
}
