using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TrampleAbility", menuName = "ScriptableObject/PassiveAbilities/TrampleAbility", order = 60)]
public class AbilityTrampleObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;
}
