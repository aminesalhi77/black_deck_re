namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "NoneAbility", menuName = "ScriptableObject/PassiveAbilities/NoneAbility", order = 60)]
internal class AbilityNoneObject : AbilityBaseObject, IConfigAbilityNone
{
	[Header("Unique")]
	[SerializeField]
	private bool isResolveImmediately; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool IsResolveImmediately
	{
		 get { } //Length: 8
	}

	public AbilityNoneObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsResolveImmediately() { }

}

