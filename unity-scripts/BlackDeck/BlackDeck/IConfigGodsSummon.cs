using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGodsSummon
{
	IConfigGodsSummonMain Main { get; }

	IReadOnlyList<IConfigGodsSummonDropType> DropTypes { get; }

	IReadOnlyList<IConfigGodsSummonItem> ExistItems { get; }

	IReadOnlyList<IConfigGodsSummonItem> NotExistItems { get; }

	IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<string> topPowerIds, IGameRandom gameRandom);

	int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom gameRandom);

	IReadOnlyList<(int, float)> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights);
}
