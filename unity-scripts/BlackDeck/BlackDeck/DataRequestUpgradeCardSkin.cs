using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestUpgradeCardSkin : BaseRequest<DataRequestUpgradeCardSkin, DataRequestUpgradeCardSkinResult>
{
	public string CardId { get; }

	public string CardSkinId { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> PriceDict { get; }

	public DataRequestUpgradeCardSkin(string cardId, string cardSkinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> priceDict)
	{
	}
}
