using System.Collections.Generic;

namespace BlackDeck;

public interface IAbilitiesWeightTags
{
	int Weight { get; }

	List<string> Tags { get; }
}
