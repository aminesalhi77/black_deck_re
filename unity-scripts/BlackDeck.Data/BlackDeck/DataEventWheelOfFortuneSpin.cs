using System.Collections.Generic;

namespace BlackDeck;

public class DataEventWheelOfFortuneSpin : IDataEventWheelOfFortuneSpin, IDataEventBase, IEventBase
{
	public bool IsGoldSpin { get; }

	public int Counter { get; }

	public IReadOnlyList<IDataModelItem> Reward { get; }

	public ConfigEnums.ResourceType Currency { get; }

	public int CurrencyAmount { get; }

	public DataEventWheelOfFortuneSpin(bool isGoldSpin, int counter, IReadOnlyList<IDataModelItem> reward, ConfigEnums.ResourceType currency, int currencyAmount)
	{
	}
}
