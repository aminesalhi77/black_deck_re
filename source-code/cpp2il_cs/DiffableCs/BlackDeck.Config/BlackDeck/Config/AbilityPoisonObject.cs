namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PoisonAbility", menuName = "ScriptableObject/PassiveAbilities/PoisonAbility", order = 60)]
internal class AbilityPoisonObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityPoisonObject() { }

	public virtual AbilityType get_AbilityType() { }

}

