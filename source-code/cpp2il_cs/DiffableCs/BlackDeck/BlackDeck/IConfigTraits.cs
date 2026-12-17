namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTraits
{

	public IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex) { }

	public IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card) { }

	public bool IsSupportTraits(IConfigCard card) { }

	public int TraitLevelMax(IConfigCard card) { }

}

