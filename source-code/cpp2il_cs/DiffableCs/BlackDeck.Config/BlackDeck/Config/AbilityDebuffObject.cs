namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DebuffAbility", menuName = "ScriptableObject/PassiveAbilities/DebuffAbility", order = 60)]
internal class AbilityDebuffObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityDebuffObject() { }

	public virtual AbilityType get_AbilityType() { }

}

