namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "LimitEffectValueAbility", menuName = "ScriptableObject/PassiveAbilities/LimitEffectValueAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
public class AbilityLimitEffectValueObject : AbilityBaseObject, IConfigAbilityLimitEffectValue
{
	[Header("Unique")]
	[SerializeField]
	protected List<AbilitiesTargetTags> limitTargetTags; //Field offset: 0xE8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags
	{
		 get { } //Length: 8
	}

	public AbilityLimitEffectValueObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_LimitTargetTags() { }

}

