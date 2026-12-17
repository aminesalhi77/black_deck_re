using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportBuffAbility", menuName = "ScriptableObject/PassiveAbilities/SupportBuffAbility", order = 60)]
internal class AbilitySupportBuff : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
