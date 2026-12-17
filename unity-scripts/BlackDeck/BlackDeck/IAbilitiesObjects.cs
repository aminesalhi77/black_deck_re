using System.Collections.Generic;

namespace BlackDeck;

public interface IAbilitiesObjects
{
	int Level { get; }

	int Ascension { get; }

	IReadOnlyList<IConfigAbilityBase> Abilities { get; }

	string ID { get; }
}
