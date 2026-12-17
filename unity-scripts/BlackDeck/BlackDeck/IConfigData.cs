using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigData
{
	IReadOnlyList<IDataPlayerRank> RanksData { get; }

	IReadOnlyList<IDataDeckDefault> DefaultDeck { get; }

	IReadOnlyList<IDataResource> ResourceData { get; }

	int DefaultLevelOpen { get; }

	IReadOnlyList<string> DefaultCardIds { get; }

	int GetExpToRank(int rank);

	int GetExpSumToRank(int rank);

	int ClampExpToRank(int exp, out int reachedRank);

	int GetRank(int rank, int exp);

	int GetResourceStartValue(ConfigEnums.ResourceType type);

	IInAppProductsConfig CreateInAppProductsConfig();

	bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus);
}
