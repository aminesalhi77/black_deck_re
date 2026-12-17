using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ResurrectionAbility", menuName = "ScriptableObject/PassiveAbilities/ResurrectionAbility", order = 60)]
internal class AbilityResurrectionObject : AbilityBaseObject, IConfigAbilityResurrection
{
	[Header("Unique")]
	[SerializeField]
	private int resurrectionTurns;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public int ResurrectionTurns => 0;
}
