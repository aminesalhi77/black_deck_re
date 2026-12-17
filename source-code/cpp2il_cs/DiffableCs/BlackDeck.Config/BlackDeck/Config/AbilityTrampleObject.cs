namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TrampleAbility", menuName = "ScriptableObject/PassiveAbilities/TrampleAbility", order = 60)]
public class AbilityTrampleObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityTrampleObject() { }

	public virtual AbilityType get_AbilityType() { }

}

