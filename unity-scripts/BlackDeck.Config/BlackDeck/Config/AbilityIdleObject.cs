using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "IdleAbility", menuName = "ScriptableObject/PassiveAbilities/IdleAbility", order = 60)]
internal class AbilityIdleObject : AbilityBaseObject, IConfigAbilityIdle
{
	[Header("Unique")]
	[SerializeField]
	private bool canAttack;

	[SerializeField]
	private bool showUI;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool CanAttack => false;

	public bool ShowUI => false;
}
