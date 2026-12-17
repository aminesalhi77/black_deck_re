namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "EvasionAbility", menuName = "ScriptableObject/PassiveAbilities/EvasionAbility", order = 60)]
internal class AbilityEvasionObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityEvasionObject() { }

	public virtual AbilityType get_AbilityType() { }

}

