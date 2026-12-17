using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "HealAbility", menuName = "ScriptableObject/PassiveAbilities/HealAbility", order = 60)]
internal class AbilityHealObject : AbilityBaseObject, IConfigAbilityHeal
{
	[SerializeField]
	[Header("Unique")]
	private bool isSkipMaxHealthCheck;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool IsSkipMaxHealthCheck => false;

	protected override void OnValidate()
	{
	}
}
