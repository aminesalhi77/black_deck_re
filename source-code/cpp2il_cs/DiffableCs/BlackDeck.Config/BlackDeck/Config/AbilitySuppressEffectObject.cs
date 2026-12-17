namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "SuppressEffectAbility", menuName = "ScriptableObject/PassiveAbilities/SuppressEffectAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilitySuppressEffectObject : AbilityBaseObject, IConfigAbilitySuppress
{
	[Header("Unique")]
	[SerializeField]
	protected bool isShowFX; //Field offset: 0xE8
	[SerializeField]
	[Space]
	protected List<AbilitiesTargetTags> suppressTargetTags; //Field offset: 0xF0

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override bool IsShowFX
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags
	{
		 get { } //Length: 8
	}

	public AbilitySuppressEffectObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override bool get_IsShowFX() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_SuppressTargetTags() { }

	protected virtual void OnValidate() { }

}

