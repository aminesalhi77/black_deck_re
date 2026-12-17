using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyAttackPatternAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyAttackPatternAbility", order = 60)]
internal class AbilityModifyAttackPatternObject : AbilityBaseObject, IConfigAbilityModifyAttackPattern
{
	[Header("Unique")]
	[SerializeField]
	private int additionalTargets;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public int AdditionalTargets => 0;
}
