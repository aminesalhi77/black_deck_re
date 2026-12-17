using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGodsSummonDropType
{
	ConfigEnums.CardTypes Type { get; }

	int TopX { get; }

	int DropWeight { get; }

	IReadOnlyList<IConfigGodsSummonWeight> Weights { get; }
}
