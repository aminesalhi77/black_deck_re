using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EvasionAbility", menuName = "ScriptableObject/PassiveAbilities/EvasionAbility", order = 60)]
internal class AbilityEvasionObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
