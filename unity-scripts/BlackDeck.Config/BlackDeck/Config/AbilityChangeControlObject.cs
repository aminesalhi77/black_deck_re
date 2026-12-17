using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChangeControlAbility", menuName = "ScriptableObject/PassiveAbilities/ChangeControlAbility", order = 60)]
internal class AbilityChangeControlObject : AbilityBaseObject, IConfigAbilityChangeControl
{
	[Header("Unique")]
	[SerializeField]
	private bool exchange;

	[SerializeField]
	private bool allowDeck;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool Exchange => false;

	public bool AllowDeck => false;
}
