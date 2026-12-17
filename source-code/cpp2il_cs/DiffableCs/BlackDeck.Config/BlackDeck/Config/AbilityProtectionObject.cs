namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ProtectionAbility", menuName = "ScriptableObject/PassiveAbilities/ProtectionAbility", order = 60)]
internal class AbilityProtectionObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityProtectionObject() { }

	public virtual AbilityType get_AbilityType() { }

}

