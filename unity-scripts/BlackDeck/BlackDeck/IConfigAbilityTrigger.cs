using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityTrigger
{
	IReadOnlyList<IAbilitiesWeightTags> WeightTags { get; }
}
