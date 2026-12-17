using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MageLuckAbility", menuName = "ScriptableObject/PassiveAbilities/MageLuckAbility", order = 60)]
internal class AbilityMageLuck : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
