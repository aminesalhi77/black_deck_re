using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigItemGenerationWeights
{
	IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight { get; }

	IReadOnlyList<IConfigItemGenerationWeight> Get(string id, ConfigEnums.WeightItemType type);
}
