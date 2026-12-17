namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DamageMultiplierAbility", menuName = "ScriptableObject/PassiveAbilities/DamageMultiplierAbility", order = 60)]
internal class AbilityDamageMultiplierObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityDamageMultiplierObject() { }

	public virtual AbilityType get_AbilityType() { }

}

