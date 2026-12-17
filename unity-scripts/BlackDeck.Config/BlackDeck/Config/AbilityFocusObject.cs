using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FocusAbility", menuName = "ScriptableObject/PassiveAbilities/FocusAbility", order = 60)]
public class AbilityFocusObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
