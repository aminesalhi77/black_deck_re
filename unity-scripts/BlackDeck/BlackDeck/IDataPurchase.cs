using System.Collections.Generic;

namespace BlackDeck;

public interface IDataPurchase : IShopItemConfig
{
	long Time { get; }

	string? OfferId { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }

	bool IsConsumed { get; }

	string? PlacementId { get; }
}
