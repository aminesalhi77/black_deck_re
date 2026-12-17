using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelTraits
{
	IReadOnlyList<IDataModelTrait> Traits { get; }

	int GetTraitLevel(string cardId);
}
