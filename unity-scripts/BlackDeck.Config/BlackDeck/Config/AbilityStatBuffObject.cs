using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatBuffAbility", menuName = "ScriptableObject/PassiveAbilities/StatBuffAbility", order = 60)]
internal class AbilityStatBuffObject : AbilityBaseObject, IConfigAbilityStatBuff
{
	[Header("Unique")]
	[SerializeField]
	private ConfigEnums.AbilityStatsType statsType;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public ConfigEnums.AbilityStatsType StatsType => ConfigEnums.AbilityStatsType.None;
}
