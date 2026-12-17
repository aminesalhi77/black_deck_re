using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCompensationBase
{
	IReadOnlyList<IDataLootConfig> Loot { get; }

	float Ltv { get; }
}
