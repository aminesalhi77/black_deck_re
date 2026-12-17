using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DamageMultiplierAbility", menuName = "ScriptableObject/PassiveAbilities/DamageMultiplierAbility", order = 60)]
internal class AbilityDamageMultiplierObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
