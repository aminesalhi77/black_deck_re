using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportParryAbility", menuName = "ScriptableObject/PassiveAbilities/SupportParryAbility", order = 60)]
public class AbilitySupportParry : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
