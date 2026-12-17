using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DamageAbility", menuName = "ScriptableObject/PassiveAbilities/DamageAbility", order = 60)]
internal class AbilityDamageObject : AbilityBaseObject
{
	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	protected override void OnValidate()
	{
	}
}
