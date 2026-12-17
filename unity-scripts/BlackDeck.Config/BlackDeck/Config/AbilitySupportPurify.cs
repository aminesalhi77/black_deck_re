using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportPurifyAbility", menuName = "ScriptableObject/PassiveAbilities/SupportPurifyAbility", order = 60)]
internal class AbilitySupportPurify : AbilitySuppressEffectObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
