using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "CardData", menuName = "ScriptableObject/CardData", order = 42)]
public class CardConfig : BaseConfig, IConfigCard, IConfigServer
{
	[Header("Card")]
	[SerializeField]
	private bool complete;

	[SerializeField]
	[Header("Card ID")]
	private string cardName;

	[SerializeField]
	private string cardImage;

	[SerializeField]
	private string cardImageUrl;

	[SerializeField]
	[Space]
	[Header("Card Data")]
	private ConfigEnums.FractionType fractionType;

	[SerializeField]
	[Space]
	private ConfigEnums.RarityType rarityType;

	[Space]
	[SerializeField]
	private ConfigEnums.CardTypes cardType;

	[SerializeField]
	private ConfigEnums.AttackTypes attackType;

	[SerializeField]
	[Space]
	private int attackTargetCount;

	[SerializeField]
	private ConfigEnums.AttackPattern attackPattern;

	[Space]
	[SerializeField]
	private ConfigEnums.CardClassType classType;

	[Space]
	[SerializeField]
	private int powerPoints;

	[SerializeField]
	[Space]
	private int strength;

	[SerializeField]
	private float strengthMod;

	[SerializeField]
	[Space]
	private float accuracy;

	[SerializeField]
	private float spellBlock;

	[SerializeField]
	private float criticalChance;

	[SerializeField]
	private float criticalDamage;

	[SerializeField]
	private float antiCriticalChance;

	[SerializeField]
	private float antiCriticalDamage;

	[Space]
	[SerializeField]
	private int maxResurrectionCount;

	[Space]
	[SerializeField]
	private SerializableDateTimeUtc unlockTime;

	[SerializeField]
	private SerializableDateTimeUtc newTime;

	[SerializeField]
	[Space]
	private string sources;

	[HideInInspector]
	[SerializeField]
	private List<string> tags;

	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> attackAbility;

	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> passiveAbility1;

	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> passiveAbility2;

	[HideInInspector]
	[SerializeField]
	private List<AbilitiesObjects> leaderAbility;

	[Space]
	[SerializeField]
	private List<AscensionConfig> ascensionInfo;

	public bool Complete => false;

	public string CardName => null;

	public string CardImage => null;

	public string CardImageUrl => null;

	public ConfigEnums.FractionType FractionType => ConfigEnums.FractionType.None;

	public ConfigEnums.RarityType RarityType => ConfigEnums.RarityType.None;

	public ConfigEnums.CardTypes CardType => ConfigEnums.CardTypes.Unit;

	public ConfigEnums.AttackTypes AttackType => ConfigEnums.AttackTypes.Melee;

	public int AttackTargetCount => 0;

	public ConfigEnums.AttackPattern AttackPattern => ConfigEnums.AttackPattern.Default;

	public ConfigEnums.CardClassType ClassType => ConfigEnums.CardClassType.None;

	public int PowerPoints => 0;

	public int Strength => 0;

	public float StrengthMod => 0f;

	public float Accuracy => 0f;

	public float SpellBlock => 0f;

	public float CriticalChance => 0f;

	public float CriticalDamage => 0f;

	public float AntiCriticalChance => 0f;

	public float AntiCriticalDamage => 0f;

	public int MaxResurrectionCount => 0;

	public string GetLocalizedName => null;

	public IReadOnlyList<string> Tags => null;

	public IReadOnlyList<IAbilitiesObjects> AttackAbility => null;

	public IReadOnlyList<IAbilitiesObjects> PassiveAbility1 => null;

	public IReadOnlyList<IAbilitiesObjects> PassiveAbility2 => null;

	public IReadOnlyList<IAbilitiesObjects> LeaderAbility => null;

	public IReadOnlyList<IConfigAscension> AscensionInfo => null;

	public DateTime UnlockTime => default;

	public string Sources => null;

	public bool IsNew(DateTime currentTime)
	{
		return false;
	}

	public bool IsAvailable(DateTime currentTime)
	{
		return false;
	}

	public IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot, IConfig config)
	{
		return null;
	}

	public IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension)
	{
		return null;
	}

	private void OnValidate()
	{
	}

	public JToken GetServerJson()
	{
		return null;
	}
}
