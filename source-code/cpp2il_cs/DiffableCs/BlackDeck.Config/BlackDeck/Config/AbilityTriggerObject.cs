namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TriggerAbility", menuName = "ScriptableObject/PassiveAbilities/TriggerAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityTriggerObject : AbilityBaseObject, IConfigAbilityTrigger
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesWeightTags> triggerTags; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesWeightTags> WeightTags
	{
		 get { } //Length: 8
	}

	public AbilityTriggerObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override IReadOnlyList<IAbilitiesWeightTags> get_WeightTags() { }

	protected virtual void OnValidate() { }

}

