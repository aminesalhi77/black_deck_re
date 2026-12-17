using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LightningAbility", menuName = "ScriptableObject/PassiveAbilities/LightningAbility", order = 60)]
internal class AbilityLightningObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
