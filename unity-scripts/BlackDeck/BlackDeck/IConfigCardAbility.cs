using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCardAbility
{
	IReadOnlyList<IAbilitiesObjects> Abilities { get; }
}
