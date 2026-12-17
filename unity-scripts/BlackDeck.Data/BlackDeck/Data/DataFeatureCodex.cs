using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeatureCodex : DataFeatureBase
{
	public int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None)
	{
		return 0;
	}

	public bool IsCardFound(string cardId)
	{
		return false;
	}

	public IReadOnlyList<IDataModelItem> GetCardReward(string cardId)
	{
		return null;
	}
}
