using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PoisonAbility", menuName = "ScriptableObject/PassiveAbilities/PoisonAbility", order = 60)]
internal class AbilityPoisonObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
