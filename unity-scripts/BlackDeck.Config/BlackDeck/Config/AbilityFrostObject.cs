using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FrostAbility", menuName = "ScriptableObject/PassiveAbilities/FrostAbility", order = 60)]
internal class AbilityFrostObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
