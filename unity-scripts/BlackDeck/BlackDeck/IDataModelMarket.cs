using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelMarket
{
	DateTime GetRefreshTime { get; }

	IReadOnlyList<IDataModelMarketSlot> Slots { get; }

	IReadOnlyDictionary<string, int> GetBuyCap { get; }

	bool Refreshed { get; }
}
