namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigTraits", menuName = "ScriptableObject/Traits/ConfigTraits", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigTraits : BaseConfig, IConfigTraits, IAutoConfigurable
{
	[SerializeField]
	private List<ConfigTraitLevel> epicLevels; //Field offset: 0x18
	[SerializeField]
	private List<ConfigTraitLevel> legendaryLevels; //Field offset: 0x20
	private IConfigTraits configTraitsImplementation; //Field offset: 0x28

	public ConfigTraits() { }

	public override IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex) { }

	public override IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card) { }

	public override bool IsSupportTraits(IConfigCard card) { }

	public override int TraitLevelMax(IConfigCard card) { }

	public override void UpdateConfig(bool strict) { }

}

