namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FocusAbility", menuName = "ScriptableObject/PassiveAbilities/FocusAbility", order = 60)]
public class AbilityFocusObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityFocusObject() { }

	public virtual AbilityType get_AbilityType() { }

}

