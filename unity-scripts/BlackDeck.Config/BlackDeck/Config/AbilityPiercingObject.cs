using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PiercingAbility", menuName = "ScriptableObject/PassiveAbilities/PiercingAbility", order = 60)]
internal class AbilityPiercingObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
