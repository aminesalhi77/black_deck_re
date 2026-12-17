namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AttackAbility", menuName = "ScriptableObject/PassiveAbilities/AttackAbility", order = 60)]
internal class AbilityAttackObject : AbilityBaseObject
{

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityAttackObject() { }

	public virtual AbilityType get_AbilityType() { }

}

