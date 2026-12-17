using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ProtectionAbility", menuName = "ScriptableObject/PassiveAbilities/ProtectionAbility", order = 60)]
internal class AbilityProtectionObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
