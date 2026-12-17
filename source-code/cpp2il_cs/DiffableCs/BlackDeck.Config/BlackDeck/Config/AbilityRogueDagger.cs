namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RogueDaggerAbility", menuName = "ScriptableObject/PassiveAbilities/RogueDaggerAbility", order = 60)]
public class AbilityRogueDagger : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityRogueDagger() { }

	public virtual AbilityType get_AbilityType() { }

}

