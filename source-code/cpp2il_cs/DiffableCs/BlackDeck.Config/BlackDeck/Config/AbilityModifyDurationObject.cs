namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ModifyDurationAbility", menuName = "ScriptableObject/PassiveAbilities/ModifyDurationAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityModifyDurationObject : AbilityBaseObject, IConfigAbilityModifyDuration
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> abilityTargetTags; //Field offset: 0xE8

	public override IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags
	{
		 get { } //Length: 8
	}

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public AbilityModifyDurationObject() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_AbilityTargetTags() { }

	public virtual AbilityType get_AbilityType() { }

	protected virtual void OnValidate() { }

}

