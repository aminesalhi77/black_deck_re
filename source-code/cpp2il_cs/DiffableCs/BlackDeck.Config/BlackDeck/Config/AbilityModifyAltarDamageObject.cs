namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyAltarDamageAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyAltarDamageAbility", order = 60)]
public class AbilityModifyAltarDamageObject : AbilityBaseObject, IConfigAbilityModifyAltarDamage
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

	public AbilityModifyAltarDamageObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsNegativeValue() { }

}

