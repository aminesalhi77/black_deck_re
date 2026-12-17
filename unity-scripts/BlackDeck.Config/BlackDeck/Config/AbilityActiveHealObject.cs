using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ActiveHealAbility", menuName = "ScriptableObject/PassiveAbilities/ActiveHealAbility", order = 60)]
internal class AbilityActiveHealObject : AbilityBaseObject, IConfigAbilityHeal
{
	[Header("Unique")]
	[SerializeField]
	private bool isSkipMaxHealthCheck;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool IsSkipMaxHealthCheck => false;

	protected override void OnValidate()
	{
	}
}
