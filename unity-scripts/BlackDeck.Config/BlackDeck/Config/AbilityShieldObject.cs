using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ShieldAbility", menuName = "ScriptableObject/PassiveAbilities/ShieldAbility", order = 60)]
internal class AbilityShieldObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
