namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ForceMeleeAbility", menuName = "ScriptableObject/PassiveAbilities/ForceMeleeAbility", order = 60)]
public class AbilityForceMeleeObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityForceMeleeObject() { }

	public virtual AbilityType get_AbilityType() { }

}

