namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MageLuckAbility", menuName = "ScriptableObject/PassiveAbilities/MageLuckAbility", order = 60)]
internal class AbilityMageLuck : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityMageLuck() { }

	public virtual AbilityType get_AbilityType() { }

}

