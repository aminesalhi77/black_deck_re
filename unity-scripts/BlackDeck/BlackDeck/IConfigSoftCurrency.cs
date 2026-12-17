using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigSoftCurrency
{
	bool HasSoftCurrency(string softCurrency);

	bool IsHidden(string softCurrency);

	IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency);

	bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange);

	bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange);
}
