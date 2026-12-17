using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DispelAbility", menuName = "ScriptableObject/PassiveAbilities/DispelAbility", order = 60)]
internal class AbilityDispelObject : AbilityBaseObject, IConfigAbilityDispel
{
	[SerializeField]
	[Header("Unique")]
	protected bool isShowFX;

	[Space]
	[SerializeField]
	protected List<AbilitiesTargetTags> dispelTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags => null;

	public bool IsShowFX => false;

	protected override void OnValidate()
	{
	}
}
