using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "NoneAbility", menuName = "ScriptableObject/PassiveAbilities/NoneAbility", order = 60)]
internal class AbilityNoneObject : AbilityBaseObject, IConfigAbilityNone
{
	[Header("Unique")]
	[SerializeField]
	private bool isResolveImmediately;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool IsResolveImmediately => false;
}
