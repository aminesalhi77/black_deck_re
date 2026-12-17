using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DistributeAbility", menuName = "ScriptableObject/PassiveAbilities/DistributeAbility", order = 60)]
internal class AbilityDistributeObject : AbilityBaseObject, IConfigAbilityDistribute
{
	[SerializeField]
	[Header("Unique")]
	private List<AbilityBaseObject> abilities;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public IReadOnlyList<IConfigAbilityBase> Abilities => null;
}
