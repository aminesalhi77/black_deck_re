using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureGodsSummon : IFeature
{
	UniTask<IReadOnlyList<ISummonItem>> Summon(int amount, ConfigEnums.ResourceType resource, int price, CancellationToken token);

	int GetSummonGemPrice();

	int GetSummonGemPrice10();

	bool CheckSummonGemPrice(int amount);

	bool CheckSummonGemPrice10();
}
