using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyDurationAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyDurationAbility", order = 60)]
internal class AbilityModifyDurationObject : AbilityBaseObject, IConfigAbilityModifyDuration
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> abilityTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags => null;

	protected override void OnValidate()
	{
	}
}
