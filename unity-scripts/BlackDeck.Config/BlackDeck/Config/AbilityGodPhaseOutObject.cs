using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "GodPhaseOut", menuName = "ScriptableObject/PassiveAbilities/GodPhaseOut", order = 60)]
public class AbilityGodPhaseOutObject : AbilityPhaseOutObject
{
	public override ConfigEnums.AbilityPhaseOutType PhaseOutType => ConfigEnums.AbilityPhaseOutType.None;
}
