using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelTower
{
	bool IsActive { get; }

	int MaxProgress { get; }

	int LastProgress { get; }

	int MaxFloor { get; }

	IReadOnlyDictionary<string, int> PricesShiftIndex { get; }

	bool WasShownOpenPopup { get; }
}
