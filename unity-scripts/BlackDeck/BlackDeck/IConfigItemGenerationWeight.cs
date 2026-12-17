using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigItemGenerationWeight
{
	string Id { get; }

	ConfigEnums.WeightItemType Type { get; }

	ConfigEnums.WeightFilterType FilterType { get; }

	string Filter { get; }

	IReadOnlyList<IWeight> Weights { get; }

	string GetRandomValue(List<string> ignoreValue, IGameRandom random);
}
