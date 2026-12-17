using System.Collections.Generic;

namespace BlackDeck;

public interface IDataPrice
{
	string ID { get; }

	ConfigEnums.PurchasedCurrency Currency { get; }

	string Price { get; }

	ConfigEnums.PurchasedProduct Product { get; }

	string Amount { get; }

	string Other { get; }

	IReadOnlyList<int> PriceList { get; }

	int GetPriceWithShift(IReadOnlyDictionary<string, int> shifts);
}
