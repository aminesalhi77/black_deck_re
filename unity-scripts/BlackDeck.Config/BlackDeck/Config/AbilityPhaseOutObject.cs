using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PhaseOutAbility", menuName = "ScriptableObject/PassiveAbilities/PhaseOutAbility", order = 60)]
public class AbilityPhaseOutObject : AbilityBaseObject, IAbilityPhaseOutObject, IConfigAbilityBase
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public virtual ConfigEnums.AbilityPhaseOutType PhaseOutType => ConfigEnums.AbilityPhaseOutType.None;
}
