namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "FireAbility", menuName = "ScriptableObject/PassiveAbilities/FireAbility", order = 60)]
internal class AbilityFireObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityFireObject() { }

	public virtual AbilityType get_AbilityType() { }

}

