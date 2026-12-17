namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SupportBuffAbility", menuName = "ScriptableObject/PassiveAbilities/SupportBuffAbility", order = 60)]
internal class AbilitySupportBuff : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilitySupportBuff() { }

	public virtual AbilityType get_AbilityType() { }

}

