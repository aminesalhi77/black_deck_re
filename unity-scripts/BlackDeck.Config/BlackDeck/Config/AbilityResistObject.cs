using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ResistAbility", menuName = "ScriptableObject/PassiveAbilities/ResistAbility", order = 60)]
internal class AbilityResistObject : AbilityBaseObject, IConfigAbilityResist
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> resistTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags => null;

	protected override void OnValidate()
	{
	}
}
