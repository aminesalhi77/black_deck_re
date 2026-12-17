using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StealthAbility", menuName = "ScriptableObject/PassiveAbilities/StealthAbility", order = 60)]
internal class AbilityStealthObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
