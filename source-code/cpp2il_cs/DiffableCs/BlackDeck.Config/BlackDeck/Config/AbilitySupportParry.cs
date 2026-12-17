namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportParryAbility", menuName = "ScriptableObject/PassiveAbilities/SupportParryAbility", order = 60)]
public class AbilitySupportParry : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilitySupportParry() { }

	public virtual AbilityType get_AbilityType() { }

}

