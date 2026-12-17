using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SuppressEffectAbility", menuName = "ScriptableObject/PassiveAbilities/SuppressEffectAbility", order = 60)]
internal class AbilitySuppressEffectObject : AbilityBaseObject, IConfigAbilitySuppress
{
	[Header("Unique")]
	[SerializeField]
	protected bool isShowFX;

	[Space]
	[SerializeField]
	protected List<AbilitiesTargetTags> suppressTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags => null;

	public bool IsShowFX => false;

	protected override void OnValidate()
	{
	}
}
