using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ForceMeleeAbility", menuName = "ScriptableObject/PassiveAbilities/ForceMeleeAbility", order = 60)]
public class AbilityForceMeleeObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
