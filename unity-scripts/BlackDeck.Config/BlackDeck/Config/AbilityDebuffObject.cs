using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DebuffAbility", menuName = "ScriptableObject/PassiveAbilities/DebuffAbility", order = 60)]
internal class AbilityDebuffObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
