using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChainDamage", menuName = "ScriptableObject/PassiveAbilities/ChainDamageAbility", order = 60)]
internal class AbilityChainDamageObject : AbilityBaseObject, IConfigAbilityChainDamage
{
	[Header("Unique")]
	[SerializeField]
	protected int maxBounces;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public int MaxBounces => 0;

	protected override void OnValidate()
	{
	}
}
