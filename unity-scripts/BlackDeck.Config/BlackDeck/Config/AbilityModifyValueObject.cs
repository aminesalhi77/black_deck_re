using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyValueAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyValueAbility", order = 60)]
internal class AbilityModifyValueObject : AbilityBaseObject, IConfigAbilityModifyValue
{
	[SerializeField]
	[Header("Unique")]
	protected List<AbilitiesTargetTags> abilityTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags => null;

	protected override void OnValidate()
	{
	}
}
