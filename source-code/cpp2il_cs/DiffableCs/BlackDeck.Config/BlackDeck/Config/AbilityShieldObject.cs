namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ShieldAbility", menuName = "ScriptableObject/PassiveAbilities/ShieldAbility", order = 60)]
internal class AbilityShieldObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityShieldObject() { }

	public virtual AbilityType get_AbilityType() { }

}

