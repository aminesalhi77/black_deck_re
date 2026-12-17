namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ResurrectionAbility", menuName = "ScriptableObject/PassiveAbilities/ResurrectionAbility", order = 60)]
internal class AbilityResurrectionObject : AbilityBaseObject, IConfigAbilityResurrection
{
	[Header("Unique")]
	[SerializeField]
	private int resurrectionTurns; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override int ResurrectionTurns
	{
		 get { } //Length: 8
	}

	public AbilityResurrectionObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override int get_ResurrectionTurns() { }

}

