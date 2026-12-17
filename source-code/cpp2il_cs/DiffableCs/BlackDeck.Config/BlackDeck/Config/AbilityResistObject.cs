namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ResistAbility", menuName = "ScriptableObject/PassiveAbilities/ResistAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityResistObject : AbilityBaseObject, IConfigAbilityResist
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> resistTargetTags; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags
	{
		 get { } //Length: 8
	}

	public AbilityResistObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_ResistTargetTags() { }

	protected virtual void OnValidate() { }

}

