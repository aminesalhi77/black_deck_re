namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChargeAltarAbility", menuName = "ScriptableObject/PassiveAbilities/ChargeAltarAbility", order = 60)]
public class AbilityChargeAltarObject : AbilityBaseObject, IConfigAbilityChargeAltar
{
	[Header("Unique")]
	[SerializeField]
	private bool isNegativeValue; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool IsNegativeValue
	{
		 get { } //Length: 8
	}

	public AbilityChargeAltarObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsNegativeValue() { }

}

