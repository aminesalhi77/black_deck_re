using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AttackAbility", menuName = "ScriptableObject/PassiveAbilities/AttackAbility", order = 60)]
internal class AbilityAttackObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
