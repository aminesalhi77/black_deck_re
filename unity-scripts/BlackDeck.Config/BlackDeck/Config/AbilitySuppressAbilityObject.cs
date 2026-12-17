using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SuppressAbilityAbility", menuName = "ScriptableObject/PassiveAbilities/SuppressAbilityAbility", order = 60)]
internal class AbilitySuppressAbilityObject : AbilitySuppressEffectObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
