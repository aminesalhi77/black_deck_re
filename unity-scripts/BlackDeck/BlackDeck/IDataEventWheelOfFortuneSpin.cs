using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventWheelOfFortuneSpin : IDataEventBase, IEventBase
{
	bool IsGoldSpin { get; }

	int Counter { get; }

	IReadOnlyList<IDataModelItem> Reward { get; }

	ConfigEnums.ResourceType Currency { get; }

	int CurrencyAmount { get; }
}
