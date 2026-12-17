namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "BuffAbility", menuName = "ScriptableObject/PassiveAbilities/BuffAbility", order = 60)]
internal class AbilityBuffObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityBuffObject() { }

	public virtual AbilityType get_AbilityType() { }

}

