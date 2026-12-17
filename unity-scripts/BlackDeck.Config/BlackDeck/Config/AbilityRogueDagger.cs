using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RogueDaggerAbility", menuName = "ScriptableObject/PassiveAbilities/RogueDaggerAbility", order = 60)]
public class AbilityRogueDagger : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
