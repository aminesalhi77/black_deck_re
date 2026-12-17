using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LimitEffectValueAbility", menuName = "ScriptableObject/PassiveAbilities/LimitEffectValueAbility", order = 60)]
public class AbilityLimitEffectValueObject : AbilityBaseObject, IConfigAbilityLimitEffectValue
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> limitTargetTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags => null;
}
