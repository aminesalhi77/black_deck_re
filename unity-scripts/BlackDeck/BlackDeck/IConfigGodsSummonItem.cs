using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGodsSummonItem
{
	string Id { get; }

	int DropWeight { get; }

	IReadOnlyList<IConfigGodsSummonWeight> Weights { get; }
}
