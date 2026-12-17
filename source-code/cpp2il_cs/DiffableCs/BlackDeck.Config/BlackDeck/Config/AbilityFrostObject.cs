namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FrostAbility", menuName = "ScriptableObject/PassiveAbilities/FrostAbility", order = 60)]
internal class AbilityFrostObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityFrostObject() { }

	public virtual AbilityType get_AbilityType() { }

}

