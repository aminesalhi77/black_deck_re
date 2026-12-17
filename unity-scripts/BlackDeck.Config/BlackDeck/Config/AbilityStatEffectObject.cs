using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StatEffectAbility", menuName = "ScriptableObject/PassiveAbilities/StatEffectAbility", order = 60)]
internal class AbilityStatEffectObject : AbilityBaseObject, IConfigAbilityStatEffect
{
	[Header("Unique")]
	[SerializeField]
	private ConfigEnums.AbilityStatsType statsType;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public ConfigEnums.AbilityStatsType StatsType => ConfigEnums.AbilityStatsType.None;
}
