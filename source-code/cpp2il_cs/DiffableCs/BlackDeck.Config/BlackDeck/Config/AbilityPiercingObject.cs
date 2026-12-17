namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PiercingAbility", menuName = "ScriptableObject/PassiveAbilities/PiercingAbility", order = 60)]
internal class AbilityPiercingObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityPiercingObject() { }

	public virtual AbilityType get_AbilityType() { }

}

