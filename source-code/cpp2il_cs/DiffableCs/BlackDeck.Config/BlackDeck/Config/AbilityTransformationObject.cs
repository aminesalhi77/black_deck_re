namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TransformationAbility", menuName = "ScriptableObject/PassiveAbilities/TransformationAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityTransformationObject : AbilityBaseObject, IConfigAbilityTransformation
{
	[Header("Inherit")]
	[SerializeField]
	private AbilitySkillsInheritSource skillsInheritSource; //Field offset: 0xE8
	[SerializeField]
	private bool inheritEffects; //Field offset: 0xEC
	[SerializeField]
	private bool inheritDamage; //Field offset: 0xED
	[Header("Unique")]
	[SerializeField]
	private TransformMode transformInto; //Field offset: 0xF0
	[SerializeField]
	private CardConfig transformationCard; //Field offset: 0xF8

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool InheritDamage
	{
		 get { } //Length: 8
	}

	public override bool InheritEffects
	{
		 get { } //Length: 8
	}

	public override AbilitySkillsInheritSource SkillsInheritSource
	{
		 get { } //Length: 8
	}

	public override IConfigCard TransformationCard
	{
		 get { } //Length: 8
	}

	public override TransformMode TransformInto
	{
		 get { } //Length: 8
	}

	public AbilityTransformationObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_InheritDamage() { }

	public override bool get_InheritEffects() { }

	public override AbilitySkillsInheritSource get_SkillsInheritSource() { }

	public override IConfigCard get_TransformationCard() { }

	public override TransformMode get_TransformInto() { }

}

