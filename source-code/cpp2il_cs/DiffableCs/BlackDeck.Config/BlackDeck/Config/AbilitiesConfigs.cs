namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "AbilitiesConfigs", menuName = "ScriptableObject/AbilitiesConfigs", order = 59)]
[Nullable(0)]
[NullableContext(1)]
internal class AbilitiesConfigs : BaseConfig, IConfigAbilities, IAutoConfigurable
{
	[Header("Special Abilities")]
	[SerializeField]
	private List<AbilityBaseObject> specialAbilities; //Field offset: 0x18
	[Header("Foil Ability")]
	[SerializeField]
	private CardAbilityConfig foilAbilityConfig; //Field offset: 0x20
	[Header("Class Abilities")]
	[SerializeField]
	private CardAbilityConfig warriorEpicAbilityConfig; //Field offset: 0x28
	[SerializeField]
	private CardAbilityConfig warriorLegendaryAbilityConfig; //Field offset: 0x30
	[SerializeField]
	[Space]
	private CardAbilityConfig supportEpicAbilityConfig; //Field offset: 0x38
	[SerializeField]
	private CardAbilityConfig supportLegendaryAbilityConfig; //Field offset: 0x40
	[SerializeField]
	[Space]
	private CardAbilityConfig mageEpicAbilityConfig; //Field offset: 0x48
	[SerializeField]
	private CardAbilityConfig mageLegendaryAbilityConfig; //Field offset: 0x50
	[SerializeField]
	[Space]
	private CardAbilityConfig rogueEpicAbilityConfig; //Field offset: 0x58
	[SerializeField]
	private CardAbilityConfig rogueLegendaryAbilityConfig; //Field offset: 0x60
	[SerializeField]
	[Space]
	private CardAbilityConfig tankEpicAbilityConfig; //Field offset: 0x68
	[SerializeField]
	private CardAbilityConfig tankLegendaryAbilityConfig; //Field offset: 0x70
	private readonly Dictionary<SpecialAbilities, IConfigAbilityBase> _specialAbilities; //Field offset: 0x78
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly Dictionary<ValueTuple`2<CardClassType, RarityType>, IConfigCardAbility> _classAbilitiesCache; //Field offset: 0x80

	public override IConfigCardAbility FoilAbilityConfig
	{
		 get { } //Length: 8
	}

	public AbilitiesConfigs() { }

	public override IConfigCardAbility get_FoilAbilityConfig() { }

	public override IConfigCardAbility GetClassAbilityConfig(CardClassType classType, RarityType rarityType) { }

	public override IConfigAbilityBase GetSpecialAbilitiesByName(SpecialAbilities abilityType) { }

	public override void UpdateConfig(bool strict) { }

}

