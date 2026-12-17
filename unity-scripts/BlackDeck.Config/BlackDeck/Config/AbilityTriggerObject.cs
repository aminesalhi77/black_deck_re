using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TriggerAbility", menuName = "ScriptableObject/PassiveAbilities/TriggerAbility", order = 60)]
internal class AbilityTriggerObject : AbilityBaseObject, IConfigAbilityTrigger
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesWeightTags> triggerTags;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IAbilitiesWeightTags> WeightTags => null;

	protected override void OnValidate()
	{
	}
}
