namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DistributeAbility", menuName = "ScriptableObject/PassiveAbilities/DistributeAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityDistributeObject : AbilityBaseObject, IConfigAbilityDistribute
{
	[Header("Unique")]
	[SerializeField]
	private List<AbilityBaseObject> abilities; //Field offset: 0xE8

	public override IReadOnlyList<IConfigAbilityBase> Abilities
	{
		 get { } //Length: 8
	}

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityDistributeObject() { }

	public override IReadOnlyList<IConfigAbilityBase> get_Abilities() { }

	public virtual AbilityType get_AbilityType() { }

}

