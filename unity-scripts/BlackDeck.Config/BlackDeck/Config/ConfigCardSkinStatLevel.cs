using UnityEngine;

namespace BlackDeck.Config;

public sealed class ConfigCardSkinStatLevel : BaseConfig, IConfigCardSkinStatLevel
{
	[SerializeField]
	private int level;

	[SerializeField]
	private ConfigEnums.AbilityStatsType primaryStatType;

	[SerializeField]
	private float primaryStatValue;

	[SerializeField]
	private ConfigEnums.AbilityStatsType bonusStatType;

	[SerializeField]
	private float bonusStatValue;

	public int Level => 0;

	public ConfigEnums.AbilityStatsType PrimaryStatType => ConfigEnums.AbilityStatsType.None;

	public float PrimaryStatValue => 0f;

	public ConfigEnums.AbilityStatsType BonusStatType => ConfigEnums.AbilityStatsType.None;

	public float BonusStatValue => 0f;
}
