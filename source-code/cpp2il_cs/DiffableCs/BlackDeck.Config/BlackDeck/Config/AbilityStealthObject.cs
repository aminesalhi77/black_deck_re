namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "StealthAbility", menuName = "ScriptableObject/PassiveAbilities/StealthAbility", order = 60)]
internal class AbilityStealthObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityStealthObject() { }

	public virtual AbilityType get_AbilityType() { }

}

