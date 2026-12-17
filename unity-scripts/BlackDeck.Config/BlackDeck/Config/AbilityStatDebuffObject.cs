using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatDebuffAbility", menuName = "ScriptableObject/PassiveAbilities/StatDebuffAbility", order = 60)]
internal class AbilityStatDebuffObject : AbilityBaseObject, IConfigAbilityStatDebuff
{
	[Header("Unique")]
	[SerializeField]
	private ConfigEnums.AbilityStatsType statsType;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public ConfigEnums.AbilityStatsType StatsType => ConfigEnums.AbilityStatsType.None;
}
