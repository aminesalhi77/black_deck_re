using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChargeAltarAbility", menuName = "ScriptableObject/PassiveAbilities/ChargeAltarAbility", order = 60)]
public class AbilityChargeAltarObject : AbilityBaseObject, IConfigAbilityChargeAltar
{
	[Header("Unique")]
	[SerializeField]
	private bool isNegativeValue;

	public override ConfigEnums.AbilityType AbilityType => ConfigEnums.AbilityType.None;

	public bool IsNegativeValue => false;
}
