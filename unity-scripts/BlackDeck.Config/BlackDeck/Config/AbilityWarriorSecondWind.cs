using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "WarriorSecondWindAbility", menuName = "ScriptableObject/PassiveAbilities/WarriorSecondWindAbility", order = 60)]
internal class AbilityWarriorSecondWind : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
