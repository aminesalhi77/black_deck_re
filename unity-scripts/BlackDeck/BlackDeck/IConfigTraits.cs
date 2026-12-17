using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTraits
{
	bool IsSupportTraits(IConfigCard card);

	IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex);

	IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card);

	int TraitLevelMax(IConfigCard card);
}
