using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyAltarDamageAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyAltarDamageAbility", order = 60)]
public class AbilityModifyAltarDamageObject : AbilityBaseObject, IConfigAbilityModifyAltarDamage
{
	[Header("Unique")]
	[SerializeField]
	private bool isNegativeValue;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool IsNegativeValue => false;
}
