using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityDistribute
{
	IReadOnlyList<IConfigAbilityBase> Abilities { get; }
}
