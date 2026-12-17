namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "WarriorSecondWindAbility", menuName = "ScriptableObject/PassiveAbilities/WarriorSecondWindAbility", order = 60)]
internal class AbilityWarriorSecondWind : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityWarriorSecondWind() { }

	public virtual AbilityType get_AbilityType() { }

}

