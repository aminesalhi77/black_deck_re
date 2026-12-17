namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ChangeControlAbility", menuName = "ScriptableObject/PassiveAbilities/ChangeControlAbility", order = 60)]
internal class AbilityChangeControlObject : AbilityBaseObject, IConfigAbilityChangeControl
{
	[Header("Unique")]
	[SerializeField]
	private bool exchange; //Field offset: 0xE8
	[SerializeField]
	private bool allowDeck; //Field offset: 0xE9

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool AllowDeck
	{
		 get { } //Length: 8
	}

	public override bool Exchange
	{
		 get { } //Length: 8
	}

	public AbilityChangeControlObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_AllowDeck() { }

	public override bool get_Exchange() { }

}

