namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DispelAbility", menuName = "ScriptableObject/PassiveAbilities/DispelAbility", order = 60)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilityDispelObject : AbilityBaseObject, IConfigAbilityDispel
{
	[Header("Unique")]
	[SerializeField]
	protected bool isShowFX; //Field offset: 0xE8
	[SerializeField]
	[Space]
	protected List<AbilitiesTargetTags> dispelTargetTags; //Field offset: 0xF0

	public virtual AbilityType AbilityType
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags
	{
		 get { } //Length: 8
	}

	public override bool IsShowFX
	{
		 get { } //Length: 8
	}

	public AbilityDispelObject() { }

	public virtual AbilityType get_AbilityType() { }

	public override IReadOnlyList<IAbilitiesTargetTags> get_DispelTargetTags() { }

	public override bool get_IsShowFX() { }

	protected virtual void OnValidate() { }

}

