using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "BuffAbility", menuName = "ScriptableObject/PassiveAbilities/BuffAbility", order = 60)]
internal class AbilityBuffObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
