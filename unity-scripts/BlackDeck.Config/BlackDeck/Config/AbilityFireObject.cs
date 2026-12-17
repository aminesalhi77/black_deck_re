using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FireAbility", menuName = "ScriptableObject/PassiveAbilities/FireAbility", order = 60)]
internal class AbilityFireObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
